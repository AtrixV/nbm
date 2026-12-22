using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Options;

public class DatabaseConfigeration 
{
  public static DbContextOptions<ApplicationContext> CreateOptions(DatabaseProvider provider, string connectionString)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ApplicationContext>();
        switch (provider) 
        {
            case DatabaseProvider.PostgreSQL:
                optionsBuilder.UseNpgsql(connectionString, options => options.MigrationsAssembly("CurrancyApp.Migrations.PostgreSQL"));
                break;
            case DatabaseProvider.SQLite:
                // Requires the Microsoft.EntityFrameworkCore.Sqlite NuGet package.
                optionsBuilder.UseSqlite(connectionString, options => options.MigrationsAssembly("CurrancyApp.Migrations.SQLite"));
                break;
            default:
                throw new NotSupportedException($"Database provider {provider} is not supported");
            
        }
        return optionsBuilder.Options;
    }
  public static async Task<bool> CheckConnection(DatabaseProvider provider, string connectionString)
  {
    var option = CreateOptions(provider, connectionString);
    var factory = new PooledDbContextFactory<ApplicationContext>(option);
    
    await using var context = await factory.CreateDbContextAsync();

    return await context.Database.CanConnectAsync();
  }
}