using Loans_Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Loans_Api.Infrastructure;

public static class ServiceCollectionExtensions
{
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
