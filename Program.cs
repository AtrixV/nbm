using System.Windows.Forms;
using DotNetEnv;
using Npgsql;
using Microsoft.Extensions.Configuration;
using System.Text.Json;

internal static class Program
{
  // [STAThread]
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
        .AddJsonFile(appSettingsFilePath, optional: true, reloadOnChange: true)
        .Build();
    

    string? connectionString = config.GetConnectionString("DefaultConnection");;
    string? database = config.GetConnectionString("Database");
    // string? username = config["DatabaseSettings:Username"];

    if (string.IsNullOrEmpty(connectionString) || 
    string.IsNullOrEmpty(database) || (database is "postgres" or "sqlite"))
    {
      
    }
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
