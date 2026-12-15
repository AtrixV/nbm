using System.Windows.Forms;

public partial class MainForm : Form
{
  private const string EmptyStateText = "Нет данных за выбранный период. Нажмите «Загрузить за месяц».";
  private readonly RatesRepository _ratesRepository;
  private bool _repositoryInitialized;

  public MainForm(RatesRepository ratesRepository)
  {
    _ratesRepository = ratesRepository ?? throw new ArgumentNullException(nameof(ratesRepository));
    InitializeComponent();
  }

  private async void MainForm_Load(object? sender, EventArgs e)
  {
    try
    {
      await EnsureRepositoryInitializedAsync();
      await RefreshCurrenciesAsync();
      await RefreshDatabaseRangeAsync();
    }
    catch (Exception exception)
    {
      databaseLabel.Text = "База данных недоступна";
      MessageBox.Show(
        this,
        $"Не удалось подключиться к базе данных.{Environment.NewLine}{exception.Message}",
        "Ошибка подключения",
        MessageBoxButtons.OK,
        MessageBoxIcon.Error);
    }
  }

  private async void ShowButton_Click(object? sender, EventArgs e)
  {
    var start = DateOnly.FromDateTime(dateFrom.Value);
    var end = DateOnly.FromDateTime(dateTo.Value);

    if (start > end)
    {
      MessageBox.Show(
        this,
        "Дата начала не может быть позже даты окончания",
        "Неправильный период",
        MessageBoxButtons.OK,
        MessageBoxIcon.Warning);
      return;
    }

    try
    {
      await EnsureRepositoryInitializedAsync();
      var selectedCurrencyId = (currencyBox.SelectedItem as CurrencyChoice)?.Id;
      var rates = await _ratesRepository.getExchangeRate(start, end, selectedCurrencyId);
      var rows = rates
        .OrderBy(rate => rate.Date)
        .ThenBy(rate => rate.CurrencyCode, StringComparer.Ordinal)
        .Select(rate => new RateGridRow(
          rate.Date,
          rate.CurrencyCode,
          rate.CurrencyName,
          rate.Nominal,
          rate.Rate))
        .ToList();

      ratesGrid.DataSource = rows;
      recordsLabel.Text = $"Записей: {rows.Count}";
      emptyStateLabel.Text = EmptyStateText;
      emptyStateLabel.Visible = rows.Count == 0;
      emptyStateLabel.BringToFront();
      await RefreshDatabaseRangeAsync();
    }
    catch (Exception exception)
    {
      MessageBox.Show(
        this,
        $"Не удалось получить курсы из базы данных.{Environment.NewLine}{exception.Message}",
        "Ошибка чтения данных",
        MessageBoxButtons.OK,
        MessageBoxIcon.Error);
    }
  }

  private async void MonthButton_Click(object? sender, EventArgs e)
  {
    var loadedDays = 0;
    var skippedDays = 0;
    var failedDays = 0;
    var errors = new List<string>();
    var today = DateOnly.FromDateTime(DateTime.Today);
    var firstDay = today.AddDays(-30);
    const int totalDays = 31;

    SetBusy(true);
    progressBar.Maximum = totalDays;
    progressBar.Value = 0;
    progressBar.Visible = true;

    try
    {
      await EnsureRepositoryInitializedAsync();

      var completedDays = 0;
      for (var date = firstDay; date <= today; date = date.AddDays(1))
      {
        databaseLabel.Text = $"Загрузка: {date:dd.MM.yyyy}";
        try
        {
          var existingRates = await _ratesRepository.getExchangeRate(date, date);
          if (existingRates.Count > 0)
          {
            skippedDays++;
          }
          else
          {
            var downloadedRates = await BnmClient.getRates(date);
            if (downloadedRates is null)
            {
              failedDays++;
              errors.Add($"{date:dd.MM.yyyy}: НБМ не вернул данные.");
            }
            else
            {
              var dayRates = downloadedRates
                .Where(rate => rate.Date == date)
                .ToList();

              if (dayRates.Count == 0)
              {
                failedDays++;
                errors.Add($"{date:dd.MM.yyyy}: за эту дату нет опубликованных курсов.");
              }
              else
              {
                var currencies = dayRates
                  .GroupBy(rate => rate.CurrencyCode, StringComparer.Ordinal)
                  .Select(group => group.First())
                  .Select(rate => new Currency
                  {
                    Code = rate.CurrencyCode,
                    Name = rate.CurrencyName
                  })
                  .ToList();

                await _ratesRepository.pushCurrencyInDB(currencies);
                await _ratesRepository.pushRateInDB(dayRates);
                loadedDays++;
              }
            }
          }
        }
        catch (Exception exception)
        {
          failedDays++;
          errors.Add($"{date:dd.MM.yyyy}: {exception.Message}");
        }

        completedDays++;
        progressBar.Value = completedDays;
        recordsLabel.Text = $"Загружено: {loadedDays}, пропущено: {skippedDays}, ошибок: {failedDays}";
      }

      await RefreshCurrenciesAsync();
      await RefreshDatabaseRangeAsync();
    }
    catch (Exception exception)
    {
      failedDays++;
      errors.Add($"Загрузка прервана: {exception.Message}");
    }
    finally
    {
      progressBar.Visible = false;
      SetBusy(false);
    }

    var summary = $"Загружено дней: {loadedDays}{Environment.NewLine}" +
                  $"Пропущено дней: {skippedDays}{Environment.NewLine}" +
                  $"С ошибкой: {failedDays}";
    if (errors.Count > 0)
    {
      summary += Environment.NewLine + Environment.NewLine +
                 string.Join(Environment.NewLine, errors.Take(5));
      if (errors.Count > 5)
      {
        summary += $"{Environment.NewLine}... и ещё {errors.Count - 5}.";
      }
    }

    MessageBox.Show(
      this,
      summary,
      "Результат загрузки",
      MessageBoxButtons.OK,
      failedDays == 0 ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
  }

  private async Task EnsureRepositoryInitializedAsync()
  {
    if (_repositoryInitialized)
    {
      return;
    }

    await _ratesRepository.InitializeAsync();
    _repositoryInitialized = true;
  }

  private async Task RefreshCurrenciesAsync()
  {
    var currencies = await _ratesRepository.getCurrencies();
    var choices = new List<CurrencyChoice>
    {
      new("Все валюты", null)
    };
    choices.AddRange(currencies
      .OrderBy(currency => currency.Code, StringComparer.Ordinal)
      .Select(currency => new CurrencyChoice(currency.Code, currency.Id)));

    currencyBox.DataSource = null;
    currencyBox.DisplayMember = nameof(CurrencyChoice.Text);
    currencyBox.DataSource = choices;
    currencyBox.SelectedIndex = 0;
  }

  private async Task RefreshDatabaseRangeAsync()
  {
    var rates = await _ratesRepository.getExchangeRate(DateOnly.MinValue, DateOnly.MaxValue);
    databaseLabel.Text = rates.Count == 0
      ? "Данные в базе: нет"
      : $"Даты в базе: {rates.Min(rate => rate.Date):dd.MM.yyyy} — {rates.Max(rate => rate.Date):dd.MM.yyyy}";
  }

  private void SetBusy(bool isBusy)
  {
    dateFrom.Enabled = !isBusy;
    dateTo.Enabled = !isBusy;
    currencyBox.Enabled = !isBusy;
    showButton.Enabled = !isBusy;
    monthButton.Enabled = !isBusy;
  }

  private sealed record CurrencyChoice(string Text, int? Id);

  private sealed record RateGridRow(
    DateOnly Date,
    string Code,
    string Name,
    int Nominal,
    decimal Rate);
}
