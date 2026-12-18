using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

public class ApplicationContextFactory : IDesignTimeDbContextFactory<ApplicationContext>
{
  private readonly string _connectionString;
  public ApplicationContextFactory(string connectionString)
  {
    _connectionString = connectionString;
  }
  
  public ApplicationContext CreateDbContext(string[] args)
  {
    var optionsBuilder = new DbContextOptionsBuilder<ApplicationContext>();
    optionsBuilder.UseNpgsql(_connectionString);

    return new ApplicationContext(optionsBuilder.Options);
  }

}