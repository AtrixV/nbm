public class ExchangeRate
{
  public int Id { get; set; }

  public string CurrencyCode { get; set; } = "";
  public string CurrencyName { get; set; } = "";

  public decimal Rate { get; set; }
  public int Nominal { get; set; }
  public DateOnly Date { get; set; }
}