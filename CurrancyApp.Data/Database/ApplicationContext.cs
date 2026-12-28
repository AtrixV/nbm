using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class ApplicationContext : IdentityDbContext<ApplicationUser>
{
  public DbSet<ExchangeRate> ExchangeRates{ get; set;} = null!;

  public ApplicationContext(DbContextOptions<ApplicationContext> options) :base(options)
  {
    
  }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ExchangeRate>().HasIndex(er => new {er.Code, er.Date}).IsUnique();
    }
}