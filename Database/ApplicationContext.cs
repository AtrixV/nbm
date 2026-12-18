using Microsoft.EntityFrameworkCore;

public class ApplicationContext : DbContext
{
  public DbSet<ExchangeRate> ExchangeRates{ get; set;} = null!;
  public DbSet<Currency> Currencys{ get; set;} = null!;

  public ApplicationContext(DbContextOptions<ApplicationContext> options) :base(options)
  {
    Database.EnsureCreated();
  }
}