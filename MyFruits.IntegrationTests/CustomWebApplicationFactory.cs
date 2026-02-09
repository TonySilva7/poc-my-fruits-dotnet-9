using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using MyFruits.API;
using MyFruits.Infrastructure.Data.Contexts;

namespace MyFruits.IntegrationTests;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        Environment.SetEnvironmentVariable("UseInMemoryProvider", "true");
        builder.UseEnvironment("IntegrationTests");
        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:SqlServer"] = "Server=localhost;Database=Integration;User Id=sa;Password=Pass123!;TrustServerCertificate=True",
                ["ConnectionStrings:Postgres"] = "Host=localhost;Database=Integration;Username=postgres;Password=Pass123!",
                ["ConnectionStrings:MySql"] = "Server=localhost;Database=Integration;User=admin;Password=Pass123!",
                ["UseInMemoryProvider"] = "true",
                ["Jwt:SigningKey"] = "integration-test-signing-key-1234567890",
                ["Jwt:Issuer"] = "integration-tests",
                ["Jwt:Audience"] = "integration-clients",
                ["DemoUser:Username"] = "admin",
                ["DemoUser:Password"] = "P@ssw0rd!",
                ["DemoUser:Role"] = "administrator",
                ["Graylog:Host"] = "localhost"
            });
        });
        builder.ConfigureServices(services =>
        {
            ReplaceDbContext<SqlServerDbContext>(services);
            ReplaceDbContext<PostgresDbContext>(services);
            ReplaceDbContext<MySqlDbContext>(services);
        });
    }

    private static void ReplaceDbContext<TContext>(IServiceCollection services) where TContext : DbContext
    {
        var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<TContext>));
        if (descriptor is not null)
        {
            services.Remove(descriptor);
        }

        services.AddDbContext<TContext>(options => options.UseInMemoryDatabase($"testdb-{typeof(TContext).Name}"));
    }
}
