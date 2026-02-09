using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MyFruits.Application.Interfaces;
using MyFruits.Application.Settings;
using MyFruits.Domain.Repositories;
using MyFruits.Infrastructure.Data.Contexts;
using MyFruits.Infrastructure.Repositories;
using MyFruits.Infrastructure.Security;
using MyFruits.Infrastructure.Stores;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;

namespace MyFruits.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var useInMemory = configuration.GetValue<bool>("UseInMemoryProvider", false) ||
                          string.Equals(configuration["ASPNETCORE_ENVIRONMENT"], "IntegrationTests",
                              StringComparison.OrdinalIgnoreCase);

        if (useInMemory)
        {
            services.AddDbContext<SqlServerDbContext>(options => options.UseInMemoryDatabase("inmemory-sqlserver"));
            services.AddDbContext<PostgresDbContext>(options => options.UseInMemoryDatabase("inmemory-postgres"));
            services.AddDbContext<MySqlDbContext>(options => options.UseInMemoryDatabase("inmemory-mysql"));
        }
        else
        {
            services.AddDbContext<SqlServerDbContext>(options =>
            {
                options.UseSqlServer(
                    configuration.GetConnectionString("SqlServer"),
                    builder => builder.MigrationsHistoryTable("__EFMigrationsHistory_SqlServer"));
            });

            services.AddDbContext<PostgresDbContext>(options =>
            {
                options.UseNpgsql(
                    configuration.GetConnectionString("Postgres"),
                    builder => builder.MigrationsHistoryTable("__EFMigrationsHistory_Postgres"));
            });

            services.AddDbContext<MySqlDbContext>(options =>
            {
                var mySqlConnection = configuration.GetConnectionString("MySql");
                var serverVersion = ServerVersion.Create(new Version(8, 0, 36), ServerType.MySql);
                options.UseMySql(
                    mySqlConnection,
                    serverVersion,
                    builder => builder.MigrationsHistoryTable("__EFMigrationsHistory_MySql"));
            });
        }

        services.AddScoped<ICustomerRepository, SqlServerCustomerRepository>();
        services.AddScoped<PostgresCustomerRepository>();
        services.AddScoped<MySqlCustomerRepository>();
        services.AddScoped<IUnitOfWork, MultiDbUnitOfWork>();

        services.AddSingleton<IRefreshTokenStore, InMemoryRefreshTokenStore>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();

        return services;
    }
}
