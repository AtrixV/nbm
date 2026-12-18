using Microsoft.EntityFrameworkCore;

public class DatabaseConfigeration 
{
  public static DbContextOptions<ApplicationContext> CreateOptions(DatabaseProvider provider, string connectionString)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ApplicationContext>();
        switch (provider) 
        {
            case DatabaseProvider.PostgreSQL:
                optionsBuilder.UseNpgsql(connectionString);
                break;
            case DatabaseProvider.SQLite:
                // Requires the Microsoft.EntityFrameworkCore.Sqlite NuGet package.
                optionsBuilder.UseSqlite(connectionString);
                break;
            default:
                throw new NotSupportedException($"Database provider {provider} is not supported");
            
        }
        return optionsBuilder.Options;
    }
}