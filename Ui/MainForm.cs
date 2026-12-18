using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;


public partial class MainForm : Form
{
  private RatesRepository? ratesRepository;

  public MainForm(){
    InitializeComponent();

    comboBox1.DisplayMember = "Code";
    comboBox1.ValueMember = "Code";

    dataGridView1.AutoGenerateColumns = false;
    dataGridView1.Columns.Clear();
    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

    dataGridView1.Columns.AddRange(
        new DataGridViewTextBoxColumn
        {
          Name = "Date",
          HeaderText = "Дата",
          DataPropertyName = nameof(ExchangeRate.Date),
          DefaultCellStyle = new DataGridViewCellStyle { Format = "dd.MM.yyyy" }
        },
        new DataGridViewTextBoxColumn
        {
          Name = "Code",
          HeaderText = "Код",
          DataPropertyName = nameof(ExchangeRate.Code)
        },
        new DataGridViewTextBoxColumn
        {
          Name = "Name",
          HeaderText = "Название",
          DataPropertyName = nameof(ExchangeRate.Name)
        },
        new DataGridViewTextBoxColumn
        {
          Name = "Nominal",
          HeaderText = "Номинал",
          DataPropertyName = nameof(ExchangeRate.Nominal)
        },
        new DataGridViewTextBoxColumn
        {
          Name = "Rate",
          HeaderText = "Курс",
          DataPropertyName = nameof(ExchangeRate.Rate),
          DefaultCellStyle = new DataGridViewCellStyle { Format = "0.######" }
        });


    Load += MainForm_Load;
    button1.Click += ShowBtn_Click;
    button2.Click += LoadBtn_Click;



  }


  private async void LoadBtn_Click(object? sender, EventArgs e)
  {
    SetLoading(true);

    try
    {

      int loaded = 0;
      int skiped = 0;
      var errors = new List<string>();

      var endDate = DateOnly.FromDateTime(DateTime.Now);
      var startDate = endDate.AddDays(-29);

      HashSet<DateOnly> haveDates = await ratesRepository.GetRateDates(startDate, endDate);

      for (var currDate = startDate; currDate <= endDate; currDate = currDate.AddDays(1))
      {
        try
        {
          if (haveDates.Contains(currDate))
          {
            skiped++;
            continue;
          }

          var newRates = await BnmClient.getRates(currDate)
            ?? throw new NoHaveDataException(currDate);
          await ratesRepository.pushRateInDB(
              newRates
            );
          loaded++;

        }

        catch (NoHaveDataException ex)
        {
          errors.Add(ex.Message);
        }
        catch (Npgsql.NpgsqlException ex)
        {
          MessageBox.Show(
            this,
            $"Не удалось загрузить В базу данных курсы валют: {ex.Message}",
            "Ошибка загрузки",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);

          errors.Add($"{currDate} - Ошибка загрузки в Базу данных");
          break;
        }
        catch (System.Exception)
        {
          errors.Add($"{currDate} - Ошибка получения данных");
        }

      }

      MessageBox.Show(
      this,
      $"Загружено дней: {loaded}\nПропущено дней: {skiped}\nС ошибкой:{errors.Count}\n{(errors.Count != 0 ? string.Join(",\n", errors) : "")}",
      "Загрузка завершена",
      MessageBoxButtons.OK,
      MessageBoxIcon.Information);
      var selectedId = comboBox1.SelectedValue is string code ? code : "Все Валюты";
      await UpdateCurrencies(selectedId);
      await UpdateTableRate();
      await UpdateDatabaseDateRange();

    }
    catch (InvalidPeriodException ex)
    {
      MessageBox.Show(
        this, ex.Message, "Неверный период", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
    catch (System.Exception ex)
    {
      MessageBox.Show(
          this,
          $"Ошибка выполнения: {ex.Message}",
          "Ошибка загрузки",
          MessageBoxButtons.OK,
          MessageBoxIcon.Error);
    }
    finally
    {
      if (dateRangeStatusLabel.Text == "Загрузка курсов...")
        dateRangeStatusLabel.Text = "Загрузка прервана";

      SetLoading(false);
    }

  }

  private async void ShowBtn_Click(object? sender, EventArgs e)
  {
    try
    {
      await UpdateTableRate();
    }
    catch (InvalidPeriodException ex)
    {
      MessageBox.Show(
        this, ex.Message, "Неверный период", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
    catch (Exception ex)
    {
      MessageBox.Show(
        this,
        $"Не удалось получить курсы: {ex.Message}",
        "Ошибка чтения данных",
        MessageBoxButtons.OK,
        MessageBoxIcon.Error);
    }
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

    if (string.IsNullOrEmpty(connectionString) ||
    !(dataBaseName is DatabaseProvider.PostgreSQL or DatabaseProvider.SQLite))
    {
      NavigateTo(new StarterPage());

    }

    var options = DatabaseConfigeration.CreateOptions(DatabaseProvider.PostgreSQL, connectionString);

    IDbContextFactory<ApplicationContext> factory =
    new PooledDbContextFactory<ApplicationContext>(options);
    await using (var db = await factory.CreateDbContextAsync())
    {
      await db.Database.MigrateAsync();
    }

    
    this.ratesRepository = new RatesRepository(factory);


    try
    {
      // await _ratesRepository.InitializeAsync();
      await UpdateCurrencies();
      await UpdateTableRate();
      await UpdateDatabaseDateRange();
    }
    catch (InvalidPeriodException ex)
    {
      MessageBox.Show(
        this, ex.Message, "Неверный период", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
    catch (Exception ex)
    {
      MessageBox.Show(
        this,
        $"Не удалось загрузить форму: {ex.Message}",
        "Ошибка инициализации",
        MessageBoxButtons.OK,
        MessageBoxIcon.Error);
    }
  }

  private async Task UpdateTableRate()
  {
    var start = DateOnly.FromDateTime(dateTimePicker1.Value);
    var end = DateOnly.FromDateTime(dateTimePicker2.Value);
    if (start > end)
      throw new InvalidPeriodException(start, end);

    string? code = comboBox1.SelectedValue is string selectedCode && selectedCode != "Все Валюты"
    ? selectedCode
    : null;

    var rates = await ratesRepository.getExchangeRate(start, end, code);
    // BnmClient.GetCurrencies();
    dataGridView1.DataSource = rates;
    recordsStatusLabel.Text = $"Записей: {rates.Count}";
    emptyStateLabel.Visible = rates.Count == 0;

    if (emptyStateLabel.Visible)
      emptyStateLabel.BringToFront();
  }

  private async Task UpdateCurrencies(string selectedCode = "Все Валюты")
  {
    var currencies = await ratesRepository.getCurrencies();

    var items = new List<string>
    {
        "Все Валюты"
    };
    items.AddRange(currencies);

    comboBox1.DataSource = null;
    comboBox1.DataSource = items;
    comboBox1.SelectedValue = selectedCode;
  }

  

  private async Task UpdateDatabaseDateRange()
  {
    var allRates = await ratesRepository.getExchangeRate(DateOnly.MinValue, DateOnly.MaxValue);
    dateRangeStatusLabel.Text = allRates.Count == 0
      ? "Даты в базе: нет данных"
      : $"Даты в базе: {allRates.Min(rate => rate.Date):dd.MM.yyyy} — {allRates.Max(rate => rate.Date):dd.MM.yyyy}";
  }

  private void SetLoading(bool isLoading)
  {
    dateTimePicker1.Enabled = !isLoading;
    dateTimePicker2.Enabled = !isLoading;
    comboBox1.Enabled = !isLoading;
    button1.Enabled = !isLoading;
    button2.Enabled = !isLoading;
    loadProgressBar.Visible = isLoading;

    if (isLoading)
      dateRangeStatusLabel.Text = "Загрузка курсов...";
  }


  public void NavigateTo(UserControl page)
  {
    this.Controls.Clear();

    page.Dock = DockStyle.Fill;
    this.Controls.Add(page);
  }
}

