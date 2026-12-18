using System.Windows.Forms;
using DotNetEnv;
using Npgsql;
using Microsoft.Extensions.Configuration;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

internal static class Program
{
  // [STAThread]
  private static async Task Main()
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
    string? dataBaseName = config.GetConnectionString("Database");
    // string? username = config["DatabaseSettings:Username"];

    if (string.IsNullOrEmpty(connectionString) || 
    string.IsNullOrEmpty(dataBaseName) || (dataBaseName is "postgres" or "sqlite"))
    {
      
    }
    if (string.IsNullOrEmpty(connectionString))
    {
      return;
    }

    ApplicationConfiguration.Initialize();

    var optionsBuilder = new DbContextOptionsBuilder<ApplicationContext>();
    var options = optionsBuilder.UseNpgsql(connectionString).Options;

    await using var database = new ApplicationContext(options);
    var ratesRepository = new RatesRepository(database);


    Application.Run(new MainForm(ratesRepository));
  }
}
