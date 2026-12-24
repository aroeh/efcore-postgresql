using Demo.Restuarants.Infrastructure.PostgreSQL.Entities;
using Demo.Restuarants.Infrastructure.PostgreSQL.Interfaces;
using Demo.Restuarants.Infrastructure.PostgreSQL.Options;
using Demo.Restuarants.Infrastructure.PostgreSQL.Repos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Demo.Restuarants.Infrastructure.PostgreSQL.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureRepos(this IServiceCollection services, IConfiguration config)
    {
        var sqlOptions = GetOptions(config);

        services.AddDbContextPool<RestuarantDbContext>(
            options => options.UseNpgsql(sqlOptions.ConnectionString)
        );

        services.AddScopedSqlRepo<RestuarantDbContext, RestuarantEntity>();
        services.AddScoped<IRestuarantRepo, RestuarantRepo>();

        services.AddScopedSqlRepo<RestuarantDbContext, BusinessHourEntity>();
        services.AddScoped<IBusinessHourRepo, BusinessHourRepo>();

        return services;
    }

    private static PostgreSqlOptions GetOptions(IConfiguration config)
    {
        var configSettings = config.GetRequiredSection(PostgreSqlOptions.ConfigKey);

        var options = configSettings.Get<PostgreSqlOptions>() ?? throw new Exception("SQL Options Configuration is missing"); ;

        if (string.IsNullOrWhiteSpace(options.ConnectionString))
        {
            throw new Exception("SQL Connection string is missing");
        }

        return options;
    }

    private static void AddScopedSqlRepo<TContext, TEntity>(this IServiceCollection services) where TContext : DbContext where TEntity : EntityBase
    {
        services.AddScoped<ISqlRepo<TContext, TEntity>, SqlRepo<TContext, TEntity>>();
    }
}
