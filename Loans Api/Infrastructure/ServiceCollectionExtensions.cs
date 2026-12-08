using Loans_Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Loans_Api.Infrastructure;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Loads and registers appsettings.json.
    /// </summary>
    public static IServiceCollection AddConfiguration(this IServiceCollection services)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        services.AddSingleton<IConfiguration>(configuration);

        return services;
    }

    /// <summary>
    /// Registers LoansDatabase.
    /// </summary>
    public static IServiceCollection AddLoansDatabase(this IServiceCollection services)
    {
        services.AddDbContext<LoansDbContext>((serviceProvider, options) =>
        {
            var configuration = serviceProvider.GetRequiredService<IConfiguration>();

            var connectionString = configuration.GetConnectionString("LoansDatabase")
                ?? throw new InvalidOperationException("The 'LoansDatabase' connection string is missing.");

            options.UseSqlite(connectionString);
        });

        return services;
    }
}
