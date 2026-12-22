using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;


public class ApplicationContextFactory : IDesignTimeDbContextFactory<ApplicationContext>
{
    public ApplicationContext CreateDbContext(string[] args)
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .Build();
        
        var connectionString = config.GetConnectionString("DefaultConnection");
        var provider = Enum.Parse<DatabaseProvider>(config["DatabaseProvider"]!);

        var options = DatabaseConfigeration.CreateOptions(provider, connectionString!);

        return new ApplicationContext(options);
    }
}