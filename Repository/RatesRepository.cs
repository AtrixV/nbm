using Microsoft.EntityFrameworkCore;

public class RatesRepository
{
  private readonly IDbContextFactory<ApplicationContext> _factory;

  
  public RatesRepository(IDbContextFactory<ApplicationContext> factory)
  {
    
    _factory = factory;
  }

  public async Task pushRateInDB(List<ExchangeRate> exchangeRates)
  {
    await using var db = await _factory.CreateDbContextAsync();
    await db.ExchangeRates.AddRangeAsync(exchangeRates);
    await db.SaveChangesAsync();
  }

  public async Task<HashSet<DateOnly>> GetRateDates(DateOnly start, DateOnly end)
  {
    await using var db = await _factory.CreateDbContextAsync();
    var dates = await db.ExchangeRates.Where(r => r.Date>= start && r.Date<= end).Select(r => r.Date).Distinct().ToListAsync();

    return dates.ToHashSet();
  }

  public async Task<List<string>> getCurrencies()
  {
    await using var db = await _factory.CreateDbContextAsync();
    var currencies = await db.ExchangeRates.Select(r => r.Code).Distinct().OrderBy(code => code).ToListAsync();
    return currencies;
  }

  public async Task<List<ExchangeRate>> getExchangeRate(DateOnly start, DateOnly end, string? code = null)
  {
    await using var db = await _factory.CreateDbContextAsync();
    var exchangeRates = await db.ExchangeRates
    .Where(r => (r.Date >= start && r.Date <= end) && (code == null || r.Code == code))
    .OrderBy(r => r.Date)
    .ThenBy(r => r.Code)
    .ToListAsync();

    return exchangeRates;
  }

  public async Task<(DateOnly? MinDate, DateOnly? MaxDate)> GetRateDateRange()
{
    await using var db = await _factory.CreateDbContextAsync();

    if (!await db.ExchangeRates.AnyAsync())
        return (null, null);

    var minDate = await db.ExchangeRates.MinAsync(rate => rate.Date);
    var maxDate = await db.ExchangeRates.MaxAsync(rate => rate.Date);

    return (minDate, maxDate);
}

  public async Task<int?> GetCount()
{
    await using var db = await _factory.CreateDbContextAsync();

    if (!await db.ExchangeRates.AnyAsync())
        return null;

    var count = await db.ExchangeRates.CountAsync();

    return count;
}

  public async Task DellAllRates()
  {
    await using var db = await _factory.CreateDbContextAsync();

    if(!await db.ExchangeRates.AnyAsync())
    {
      return;
    }

    await db.ExchangeRates.ExecuteDeleteAsync();
  }


}

