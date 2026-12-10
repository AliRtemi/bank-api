using BankApi.Application.Common.Absteraction;
using BankApi.Application.Common.Abstractions;
using BankApi.Infrastructure.Persistence;
using BankApi.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BankApi.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        bool isDevelopment = false)
    {
        var connectionString = configuration.GetConnectionString("BankDb")
            ?? throw new InvalidOperationException("Connection string 'BankDb' is missing.");

        services.AddDbContext<BankDbContext>(options =>
        {
            options.UseNpgsql(connectionString);
            if (isDevelopment)
            {
                options.EnableSensitiveDataLogging();
            }
        });

        services.AddScoped<IBankDbContext>(sp =>
            sp.GetRequiredService<BankDbContext>());

        services.AddSingleton<IClock, SystemClock>();
        services.AddSingleton<IAccountNumberGenerator, AccountNumberGenerator>();

        return services;
    }
}