using BankApi.Application.Common.Absteraction;
using BankApi.Application.Common.Abstractions;
using BankApi.Infrastructure.Persistence;
using BankApi.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using BankApi.Infrastructure.Persistence.Repositories;
using BankApi.Application.Accounts.Queries;
using BankApi.Infrastructure.Persistence.Queries;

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

        services.AddSingleton<IClock, SystemClock>();
        services.AddSingleton<IAccountNumberGenerator, AccountNumberGenerator>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<ITransactionRepository, TransactionRepository>();
        services.AddScoped<IReportQueries, ReportQueries>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IAccountQueries, AccountQueries>();

        return services;
    }
}