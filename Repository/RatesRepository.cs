using Npgsql;
using NpgsqlTypes;
using Microsoft.EntityFrameworkCore;
using Npgsql.EntityFrameworkCore.PostgreSQL;

public class RatesRepository
{
  private readonly NpgsqlDataSource _dataSource;

  
  public RatesRepository(NpgsqlDataSource dataSource)
  {
    _dataSource = dataSource;
  }

  public async Task InitializeAsync()
  {
    const string sql = """
      CREATE TABLE IF NOT EXISTS currencies(
        id INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
        code VARCHAR(3) NOT NULL UNIQUE,
        name VARCHAR(100) NOT NULL
      );
      CREATE TABLE IF NOT EXISTS exchange_rates(
        id INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
        currency_id INTEGER NOT NULL REFERENCES currencies(id),
        rate NUMERIC(18, 6) NOT NULL,
        unit INTEGER NOT NULL,
        date DATE NOT NULL,
        UNIQUE(currency_id, date)
      );
    """;


    await using var command = _dataSource.CreateCommand(sql);
    await command.ExecuteNonQueryAsync();
  }

  public async Task pushCurrencyInDB(List<Currency> currencies)
  {
    var sql = """
      INSERT INTO currencies(code, name)
      SELECT
          data.code,
          data.name
      FROM UNNEST(
          @codes::varchar[],
          @names::varchar[]
      ) AS data(code, name)
      ON CONFLICT (code)
      DO NOTHING;
    """;
    var codes = currencies.Select(x => x.Code).ToArray();
    var names = currencies.Select(x => x.Name).ToArray();

    await using var command = _dataSource.CreateCommand(sql);

    command.Parameters.AddWithValue("codes", codes);
    command.Parameters.AddWithValue("names", names);


    await command.ExecuteNonQueryAsync();
  }

  public async Task pushRateInDB(List<ExchangeRate> exchangeRates)
  {



    var sql = """
      INSERT INTO exchange_rates(currency_id, rate, unit, date)
      SELECT
          c.id,
          data.rate,
          data.unit,
          data.date
      FROM UNNEST(
          @codes::varchar[],
          @rates::numeric[],
          @units::integer[],
          @dates::date[]
      ) AS data(code, rate, unit, date)
      JOIN currencies c ON c.code = data.code
      ON CONFLICT (currency_id, date)
      DO NOTHING;
    """;
    var codes = exchangeRates.Select(x => x.Currency.Code).ToArray();
    var rates = exchangeRates.Select(x => x.Rate).ToArray();
    var units = exchangeRates.Select(x => x.Nominal).ToArray();
    var dates = exchangeRates.Select(x => x.Date).ToArray();

    await using var command = _dataSource.CreateCommand(sql);

    command.Parameters.AddWithValue("codes", codes);
    command.Parameters.AddWithValue("rates", rates);
    command.Parameters.AddWithValue("units", units);
    command.Parameters.AddWithValue("dates", dates);

    await command.ExecuteNonQueryAsync();
  }

  private async Task<List<ExchangeRate>> getNeededExchangeRate(List<ExchangeRate> exchangeRates, DateOnly start, DateOnly end)
  {
    var neededExchangeRates = new List<ExchangeRate>();
    var existingDates = new List<DateOnly>();

    var sql = """
      SELECT DISTINCT date FROM exchange_rates 
      WHERE date BETWEEN @start AND @end
      ORDER BY date
    """;
    await using var comand = _dataSource.CreateCommand(sql);

    comand.Parameters.AddWithValue("start", start);
    comand.Parameters.AddWithValue("end", end);

    await using var reader = await comand.ExecuteReaderAsync();

    while (await reader.ReadAsync())
    {
      existingDates.Add(DateOnly.FromDateTime(reader.GetDateTime(0)));
    }
    
    neededExchangeRates = exchangeRates
      .Where(rate => !existingDates.Contains(rate.Date))
      .ToList();

    return neededExchangeRates;
  }

  public async Task<HashSet<DateOnly>> GetRateDates(DateOnly start, DateOnly end)
  {
    const string sql = """
        SELECT DISTINCT date
        FROM exchange_rates
        WHERE date BETWEEN @start AND @end;
        """;

    await using var command = _dataSource.CreateCommand(sql);
    command.Parameters.AddWithValue("start", start);
    command.Parameters.AddWithValue("end", end);

    await using var reader = await command.ExecuteReaderAsync();
    var dates = new HashSet<DateOnly>();

    while (await reader.ReadAsync())
    {
      dates.Add(DateOnly.FromDateTime(reader.GetDateTime(0)));
    }

    return dates;
  }

  public async Task<List<Currency>> getCurrencies()
  {
    var sql = """
      SELECT * FROM currencies
    """;
    await using var comand = _dataSource.CreateCommand(sql);
    await using var reader = await comand.ExecuteReaderAsync();
    var currencies = new List<Currency>();

    while (await reader.ReadAsync())
    {
      currencies.Add(new Currency
      {
        Id = reader.GetInt32(0),
        Code = reader.GetString(1),
        Name = reader.GetString(2)
      });
    }
    return currencies;
  }

  public async Task<List<ExchangeRate>> getExchangeRate(DateOnly start, DateOnly end, int? id = null)
  {


    var sql = """
      SELECT e.id, c.code, c.name, e.unit, e.rate, e.date FROM exchange_rates e 
      JOIN currencies c ON c.id = e.currency_id
      WHERE (e.date BETWEEN @start AND @end) AND (@id IS NULL OR c.id = @id)
      ORDER BY e.date, c.code
    """;
    await using var comand = _dataSource.CreateCommand(sql);

    comand.Parameters.AddWithValue("start", start);
    comand.Parameters.AddWithValue("end", end);
    comand.Parameters.AddWithValue("id", NpgsqlDbType.Integer, (object?)id ?? DBNull.Value);
    await using var reader = await comand.ExecuteReaderAsync();
    var exchangeRates = new List<ExchangeRate>();

    while (await reader.ReadAsync())
    {
      exchangeRates.Add(new ExchangeRate
      {
        Id = reader.GetInt32(0),
        Currency = new Currency{
          Code = reader.GetString(1),
          Name = reader.GetString(2)
        },
        Nominal = reader.GetInt32(3),
        Rate = reader.GetDecimal(4),
        Date  = DateOnly.FromDateTime(reader.GetDateTime(5))
      });
    }
    return exchangeRates;
  }


}

