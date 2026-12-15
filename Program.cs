using System.Windows.Forms;
using Npgsql;

internal static class Program
{
  [STAThread]
  private static void Main()
  {
    const string connectionString = "Host=localhost;Port=5432;Username=appuser;Password=;Database=currency_db";

    ApplicationConfiguration.Initialize();

    using var dataSource = NpgsqlDataSource.Create(connectionString);
    var ratesRepository = new RatesRepository(dataSource);
    Application.Run(new MainForm(ratesRepository));
  }
}
