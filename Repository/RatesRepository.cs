using Microsoft.EntityFrameworkCore;

public class RatesRepository
{
  private readonly ApplicationContext _dataBase;

  
  public RatesRepository(ApplicationContext dataBase)
  {
    _dataBase = dataBase;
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

  public async Task<List<string>> getCurrencies()
  {
    var currencies = await _dataBase.ExchangeRates.Select(r => r.Code).Distinct().OrderBy(code => code).ToListAsync();
    return currencies;
  }

  public async Task<List<ExchangeRate>> getExchangeRate(DateOnly start, DateOnly end, string? code = null)
  {

    var exchangeRates = await _dataBase.ExchangeRates
    .Where(r => (r.Date >= start && r.Date <= end) && (code == null || r.Code == code))
    .OrderBy(r => r.Date)
    .ThenBy(r => r.Code)
    .ToListAsync();

    return exchangeRates;
  }


}

