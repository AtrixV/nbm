using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class ApplicationContext : IdentityDbContext<ApplicationUser>
{
  public DbSet<ExchangeRate> ExchangeRates{ get; set;} = null!;

  public ApplicationContext(DbContextOptions<ApplicationContext> options) :base(options)
  {
    
  }
}