using System.Windows.Forms;
using DotNetEnv;
using Npgsql;
using Microsoft.Extensions.Configuration;
using System.Text.Json;

internal static class Program
{
  [STAThread]
  private static void Main()
  {
    var basepath = AppContext.BaseDirectory;
    string appSettingsFilePath = Path.Combine(basepath,"appsettings.json");
    Env.Load();

    
    if (!File.Exists(appSettingsFilePath) || string.IsNullOrWhiteSpace(File.ReadAllText(appSettingsFilePath)))
    {
      File.WriteAllText(appSettingsFilePath, "{}");
    }

    var config = new ConfigurationBuilder()
        .SetBasePath(Directory.GetCurrentDirectory())
        .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
        .Build();
    string? host = config["DatabaseSettings:Host"];
    int port = config.GetValue<int>("DatabaseSettings:Port");
    string? username = config["DatabaseSettings:Username"];
    string? database = config["DatabaseSettings:Database"];
    string? password = config["DatabaseSettings:Password"];

    if (string.IsNullOrEmpty(host) || 
    string.IsNullOrEmpty(username) || 
    string.IsNullOrEmpty(database) ||
    string.IsNullOrEmpty(password) || 
    port == 0)
    {
      
    }




    string? connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION_STRING");
    if (string.IsNullOrEmpty(connectionString))
    {
      return;
    }

    ApplicationConfiguration.Initialize();

    using var dataSource = NpgsqlDataSource.Create(connectionString);
    var ratesRepository = new RatesRepository(dataSource);
    Application.Run(new MainForm(ratesRepository));
  }
}
