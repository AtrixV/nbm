using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;


public partial class MainForm : Form
{
  private ServiceProvider? _identityServices;
  private IdentityAuthService? _authService;
  public PageManager pageManager{get; private set;}
  public AppConfiguration appConfiguration{get;} = new(AppContext.BaseDirectory);

  public MainForm(){
    InitializeComponent();
    pageManager = new(this);

    pageManager.Register("Start", () => new StarterPage());
    pageManager.Register("PostgreSQL", () => new PostgresqlAddPage());
    pageManager.Register("Sqlite", () => new SqliteAddPage());
    

    Load += MainForm_Load;
    FormClosed += (_, _) => _identityServices?.Dispose();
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
      ConfigureIdentity(options);

      var ratesRepository = new RatesRepository(factory);
      OpenLogin(ratesRepository);

    }
    else
    {
      pageManager.Navigate("Start");
      
    }


  }

  public void ConfigureIdentity(DbContextOptions<ApplicationContext> options)
  {
    var services = new ServiceCollection();

    services.AddLogging();
    services.AddScoped<ApplicationContext>(
      _ => new ApplicationContext(options));

    services.AddIdentityCore<ApplicationUser>(identityOptions =>
    {
      identityOptions.Password.RequiredLength = 8;
      identityOptions.Lockout.AllowedForNewUsers = true;
      identityOptions.Lockout.MaxFailedAccessAttempts = 5;
      identityOptions.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    })
    .AddEntityFrameworkStores<ApplicationContext>();

    _identityServices?.Dispose();
    _identityServices = services.BuildServiceProvider();
    _authService = new IdentityAuthService(
      _identityServices.GetRequiredService<IServiceScopeFactory>());
  }

  public void OpenLogin(RatesRepository ratesRepository)
  {
    pageManager.Register("Rates", () => new RatesPage(ratesRepository));
    var authService = _authService
      ?? throw new InvalidOperationException("Identity is not configured.");
    pageManager.Register("Login", () => new LoginPage(authService));
    pageManager.Register("Register", () => new RegisterPage(authService));
    pageManager.Navigate("Login");
  }

}

