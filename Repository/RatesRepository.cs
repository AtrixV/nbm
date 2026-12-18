using Microsoft.EntityFrameworkCore;

public class RatesRepository
{
  private readonly ApplicationContext _dataBase;

  
  public RatesRepository(ApplicationContext dataBase)
  {
    _dataBase = dataBase;
  }

  // public async Task InitializeAsync()
  // {
  //   const string sql = """
  //     CREATE TABLE IF NOT EXISTS currencies(
  //       id INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  //       code VARCHAR(3) NOT NULL UNIQUE,
  //       name VARCHAR(100) NOT NULL
  //     );
  //     CREATE TABLE IF NOT EXISTS exchange_rates(
  //       id INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  //       currency_id INTEGER NOT NULL REFERENCES currencies(id),
  //       rate NUMERIC(18, 6) NOT NULL,
  //       unit INTEGER NOT NULL,
  //       date DATE NOT NULL,
  //       UNIQUE(currency_id, date)
  //     );
  //   """;


  //   await using var command = _dataSource.CreateCommand(sql);
  //   await command.ExecuteNonQueryAsync();
  // }

  public async Task pushCurrencyInDB(List<Currency> currencies)
  {
    await _dataBase.Currencys.AddRangeAsync(currencies);
    await _dataBase.SaveChangesAsync();
  }

  public async Task pushRateInDB(List<ExchangeRate> exchangeRates)
  {
    await _dataBase.ExchangeRates.AddRangeAsync(exchangeRates);
    await _dataBase.SaveChangesAsync();
  }

  public async Task<HashSet<DateOnly>> GetRateDates(DateOnly start, DateOnly end)
  {
    var dates = await _dataBase.ExchangeRates.Where(r => r.Date>= start && r.Date<= end).Select(r => r.Date).Distinct().ToListAsync();

    return dates.ToHashSet();
  }

  public async Task<List<Currency>> getCurrencies()
  {
    var currencies = await _dataBase.Currencys.OrderBy(c => c.Code).ToListAsync();
    return currencies;
  }

  public async Task<List<ExchangeRate>> getExchangeRate(DateOnly start, DateOnly end, int? id = null)
  {

    var exchangeRates = await _dataBase.ExchangeRates
    .Include(r => r.Currency)
    .Where(r => (r.Date >= start && r.Date <= end) && (id == null || r.CurrencyID == id))
    .OrderBy(r => r.Date)
    .ThenBy(r => r.Currency.Code)
    .ToListAsync();

    return exchangeRates;
  }


}

