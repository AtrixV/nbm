using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

public partial class SqliteAddPage : UserControl
{
  public SqliteAddPage()
  {
    InitializeComponent();
    
  }

  private void CancelButton_Click(object? sender, System.EventArgs e)
  {
    if (FindForm() is MainForm mainForm)
    {
      mainForm.pageManager.Navigate("Start");
    }

  }

  private async void NextButton_Click(object? sender, System.EventArgs e)
  {
    try
    {


      var db = this.DbBox.Text;

      if (string.IsNullOrWhiteSpace(db))
        db = "currancy.db";

      var connectionString = $"Data Source={db}";
      var options = DatabaseConfigeration.CreateOptions(DatabaseProvider.SQLite, connectionString);
      var factory = new PooledDbContextFactory<ApplicationContext>(options);

      await using var context = await factory.CreateDbContextAsync();
      await context.Database.MigrateAsync();


      var ratesRepository = new RatesRepository(factory);
      if (FindForm() is MainForm mainForm)
      {
        mainForm.ConfigureIdentity(options);
        await mainForm.appConfiguration.SetDataBaseProvider(DatabaseProvider.SQLite);
        await mainForm.appConfiguration.SetDataBaseConnectionString(connectionString);
        mainForm.pageManager.Register("Rates", () => new RatesPage(ratesRepository));
        mainForm.pageManager.Navigate("Rates");
      }
    }
    catch (System.Exception ex)
    {
      MessageBox.Show($"Ошибка С Бвзой данных: {ex}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
      return;
    }

  }
}