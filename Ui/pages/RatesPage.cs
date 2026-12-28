using Microsoft.EntityFrameworkCore;

public partial class RatesPage : UserControl
{

  private readonly RatesRepository _ratesRepository;
  private readonly BnmClient _bnmClient = new();
  public RatesPage(RatesRepository ratesRepository)
  {
    _ratesRepository = ratesRepository;
    InitializeComponent();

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

      HashSet<DateOnly> haveDates = await _ratesRepository.GetRateDates(startDate, endDate);

      string currDateText;

      for (var currDate = startDate; currDate <= endDate; currDate = currDate.AddDays(1))
      {
          currDateText = currDate.ToString("dd.MM.yyyy");
        try
        {
          if (haveDates.Contains(currDate))
          {
            skiped++;
            continue;
          }

          var newRates = await _bnmClient.getRates(currDate);
          if (newRates == null || newRates.Count == 0)
            throw new NoHaveDataException(currDate);
          
          await _ratesRepository.pushRateInDB(
              newRates
            );

          loaded++;

        }
        catch (HttpRequestException)
        {
          errors.Add($"{currDateText} - Отсутствует подключение к интернету");
          MessageBox.Show("Отсутствует Подключение у интернету. Добавление остановлено", "Подключитесь к интернету", MessageBoxButtons.OK, MessageBoxIcon.Error);
          break;
        }
        catch (NoHaveDataException ex)
        {
          errors.Add($"{currDateText} - {ex.Message}");
        }
        catch (DbUpdateException)
        {
          errors.Add($"{currDateText} - Ошибка Записи, Запись уже существует");
        }
        catch (System.Exception)
        {
          errors.Add($"{currDateText} - Ошибка получения данных");
        }

      }

      MessageBox.Show(
      this,
      $"Загружено дней: {loaded}\nПропущено дней: {skiped}\nС ошибкой:{errors.Count}\n{(errors.Count != 0 ? string.Join(",\n", errors) : "")}",
      "Загрузка завершена",
      MessageBoxButtons.OK,
      MessageBoxIcon.Information);
      var selectedCode = comboBox1.SelectedItem is string code ? code : "Все Валюты";
      await UpdateCurrencies(selectedCode);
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

    string? code = comboBox1.SelectedItem is string selectedCode && selectedCode != "Все Валюты"
    ? selectedCode
    : null;

    var rates = await _ratesRepository.getExchangeRate(start, end, code);
    // BnmClient.GetCurrencies();
    dataGridView1.DataSource = rates;
    recordsStatusLabel.Text = $"Записей: {rates.Count}";
    emptyStateLabel.Visible = rates.Count == 0;

    if (emptyStateLabel.Visible)
      emptyStateLabel.BringToFront();
  }

  private async Task UpdateCurrencies(string selectedCode = "Все Валюты")
  {
    var currencies = await _ratesRepository.getCurrencies();

    var items = new List<string>
    {
        "Все Валюты"
    };
    items.AddRange(currencies);

    comboBox1.DataSource = null;
    comboBox1.DataSource = items;
    comboBox1.SelectedItem = items.Contains(selectedCode) ? selectedCode : "Все Валюты";
  }



  private async Task UpdateDatabaseDateRange()
  {
    var (minDate, maxDate) = await _ratesRepository.GetRateDateRange();
    dateRangeStatusLabel.Text = minDate == null || maxDate == null
      ? "Даты в базе: нет данных"
      : $"Даты в базе: {minDate:dd.MM.yyyy} — {maxDate:dd.MM.yyyy}";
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

  private async void button3_Click(object? sender, System.EventArgs e)
  {
    await _ratesRepository.DellAllRates();

    await UpdateCurrencies();
    await UpdateTableRate();
    await UpdateDatabaseDateRange();
  }
}