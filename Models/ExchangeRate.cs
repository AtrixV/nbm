public class ExchangeRate
{
  public int Id { get; set; }
  public decimal Rate { get; set; }
  public int Nominal { get; set; }
  public DateOnly Date { get; set; }

  public string CurrencyID { get; set; } = "";
  public Currency Currency { get; set; } = new Currency();

}