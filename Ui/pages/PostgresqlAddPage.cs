
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

public partial class PostgresqlAddPage : UserControl
{
  public PostgresqlAddPage()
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
      
      var host = this.HostBox.Text;
      var port = this.PortBox.Text;
      var username = this.UserBox.Text;
      var pass = this.PassBox.Text;
      var db = this.DbBox.Text;

      if(string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(port) || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(pass))
      {
        MessageBox.Show("Заполните все обязательные поля", "Ошибка заполнения", MessageBoxButtons.OK, MessageBoxIcon.Error);
        return;
      }

      if (string.IsNullOrWhiteSpace(db))
        db = "currency_db";

      bool connect = await DatabaseConfigeration.CheckConnection(DatabaseProvider.PostgreSQL, 
      $"Host={host};Port={port};Username={username};Password={pass};Database=postgres");
      if (!connect)
      {
        MessageBox.Show("Ошибка подключения, Проверьте введенные данные", "Ошибка заполнения", MessageBoxButtons.OK, MessageBoxIcon.Error);
        return;
      }
      
      var connectionString = $"Host={host};Port={port};Username={username};Password={pass};Database={db}";
      var options = DatabaseConfigeration.CreateOptions(DatabaseProvider.PostgreSQL, connectionString);
      var factory = new PooledDbContextFactory<ApplicationContext>(options);

      await using var context = await factory.CreateDbContextAsync();
      await context.Database.MigrateAsync();


      var ratesRepository = new RatesRepository(factory);
      if (FindForm() is MainForm mainForm)
      {
        mainForm.ConfigureIdentity(options);
        await mainForm.appConfiguration.SetDataBaseProvider(DatabaseProvider.PostgreSQL);
        await mainForm.appConfiguration.SetDataBaseConnectionString(connectionString);
        mainForm.pageManager.Register("Rates", ()=> new RatesPage(ratesRepository));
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