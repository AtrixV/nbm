using Microsoft.Extensions.Configuration;
using System.Text.Json;
using System.Text.Json.Nodes;

public class AppConfiguration
{
  private readonly IConfigurationRoot _config;
  private readonly string _path;

  public AppConfiguration(string path)
  {
    _path = Path.Combine(path, "appsettings.json");

    if (!File.Exists(_path) || string.IsNullOrWhiteSpace(File.ReadAllText(_path)))
    {
      File.WriteAllText(_path, "{}");
    }

    _config = new ConfigurationBuilder()
      .SetBasePath(path)
      .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
      .Build();
  }

  public string? GetConnectionString() =>
    _config.GetConnectionString("DefaultConnection");


  public DatabaseProvider? GetConnectionProvider() {
    string? value = _config["DatabaseProvider"];

    if (Enum.TryParse<DatabaseProvider>(value, out var provider))
      return provider;
    return null;
  }


  public async Task SetDataBaseProvider(DatabaseProvider provider)
  {
    var json = JsonNode.Parse(await File.ReadAllTextAsync(_path));

    json!["DatabaseProvider"] = provider.ToString();
    await Save(json);
  }

  public async Task SetDataBaseConnectionString(string connectionString)
  {
    var json = JsonNode.Parse(await File.ReadAllTextAsync(_path));

    json!["ConnectionStrings"] ??= new JsonObject();

    json!["ConnectionStrings"]!["DefaultConnection"] = connectionString;
    await Save(json);
  }


  private async Task Save(JsonNode json)
  {
    var options = new JsonSerializerOptions
    {
      WriteIndented = true
    };

    await File.WriteAllTextAsync(_path, json.ToJsonString(options));
    _config.Reload();
  }
}