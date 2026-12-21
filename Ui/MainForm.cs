using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;


public partial class MainForm : Form
{
  private RatesRepository? ratesRepository {get; set;}

  public MainForm(){
    InitializeComponent();

    // comboBox1.DisplayMember = "Code";
    // comboBox1.ValueMember = "Code";

    // dataGridView1.AutoGenerateColumns = false;
    // dataGridView1.Columns.Clear();
    // dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

    // dataGridView1.Columns.AddRange(
    //     new DataGridViewTextBoxColumn
    //     {
    //       Name = "Date",
    //       HeaderText = "Дата",
    //       DataPropertyName = nameof(ExchangeRate.Date),
    //       DefaultCellStyle = new DataGridViewCellStyle { Format = "dd.MM.yyyy" }
    //     },
    //     new DataGridViewTextBoxColumn
    //     {
    //       Name = "Code",
    //       HeaderText = "Код",
    //       DataPropertyName = nameof(ExchangeRate.Code)
    //     },
    //     new DataGridViewTextBoxColumn
    //     {
    //       Name = "Name",
    //       HeaderText = "Название",
    //       DataPropertyName = nameof(ExchangeRate.Name)
    //     },
    //     new DataGridViewTextBoxColumn
    //     {
    //       Name = "Nominal",
    //       HeaderText = "Номинал",
    //       DataPropertyName = nameof(ExchangeRate.Nominal)
    //     },
    //     new DataGridViewTextBoxColumn
    //     {
    //       Name = "Rate",
    //       HeaderText = "Курс",
    //       DataPropertyName = nameof(ExchangeRate.Rate),
    //       DefaultCellStyle = new DataGridViewCellStyle { Format = "0.######" }
    //     });


    Load += MainForm_Load;



  }


  private async void MainForm_Load(object? sender, EventArgs e)
  {
    var basepath = AppContext.BaseDirectory;
    string appSettingsFilePath = Path.Combine(basepath, "appsettings.json");

    if (!File.Exists(appSettingsFilePath) || string.IsNullOrWhiteSpace(File.ReadAllText(appSettingsFilePath)))
    {
      File.WriteAllText(appSettingsFilePath, "{}");
    }

    var config = new ConfigurationBuilder()
        .SetBasePath(Directory.GetCurrentDirectory())
        .AddJsonFile(appSettingsFilePath, optional: true, reloadOnChange: true)
        .Build();



    string? connectionString = config.GetConnectionString("DefaultConnection"); ;
    DatabaseProvider? dataBaseName = Enum.Parse<DatabaseProvider>(
    config["DatabaseProvider"]!);
    // string? username = config["DatabaseSettings:Username"];

    if (!(string.IsNullOrEmpty(connectionString)) ||
    (dataBaseName is DatabaseProvider.PostgreSQL or DatabaseProvider.SQLite))
    {
      var options = DatabaseConfigeration.CreateOptions(DatabaseProvider.PostgreSQL, connectionString!);

      IDbContextFactory<ApplicationContext> factory =
      new PooledDbContextFactory<ApplicationContext>(options);
      await using (var db = await factory.CreateDbContextAsync())
      {
        await db.Database.MigrateAsync();
      }

      ratesRepository = new RatesRepository(factory);

      NavigateTo(new RatesPage(ratesRepository));

    }
    else
    {
      NavigateTo(new StarterPage());
      
    }


  }

  public void NavigateTo(UserControl page)
  {
    this.Controls.Clear();

    page.Dock = DockStyle.Fill;
    this.Controls.Add(page);
  }
}

