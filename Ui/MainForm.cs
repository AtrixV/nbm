using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;


public partial class MainForm : Form
{
  public PageManager pageManager{get; private set;}
  public AppConfiguration appConfiguration{get;} = new(AppContext.BaseDirectory);

  public MainForm(){
    InitializeComponent();
    pageManager = new(this.mainpanel);

    pageManager.Register("Start", () => new StarterPage());
    pageManager.Register("PostgreSQL", () => new PostgresqlAddPage());
    pageManager.Register("Sqlite", () => new SqliteAddPage());
    

    Load += MainForm_Load;
  }


  private async void MainForm_Load(object? sender, EventArgs e)
  {




    string? connectionString = appConfiguration.GetConnectionString();
    DatabaseProvider? dataBaseName = appConfiguration.GetConnectionProvider();

    if (!string.IsNullOrWhiteSpace(connectionString) &&
    dataBaseName != null && await DatabaseConfigeration.CheckConnection(dataBaseName.Value, connectionString))
    {
      var options = DatabaseConfigeration.CreateOptions(dataBaseName.Value, connectionString!);

      IDbContextFactory<ApplicationContext> factory =
      new PooledDbContextFactory<ApplicationContext>(options);
      await using (var db = await factory.CreateDbContextAsync())
      {
        await db.Database.MigrateAsync();
      }

      var ratesRepository = new RatesRepository(factory);
      pageManager.Register("Rates", () => new RatesPage(ratesRepository));

      pageManager.Navigate("Rates");

    }
    else
    {
      pageManager.Navigate("Start");
      
    }


  }




  private void CenterPanel()
  {
    this.mainpanel.Left = (this.ClientSize.Width - this.mainpanel.Width) / 2;
    this.mainpanel.Top = (this.ClientSize.Height - this.mainpanel.Height) / 2;
  }
}

