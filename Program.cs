using System.Windows.Forms;
using DotNetEnv;
using Npgsql;

internal static class Program
{
  [STAThread]
  private static void Main()
  {
    Env.Load();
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
