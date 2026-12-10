using BankApi.Application.Accounts;
using BankApi.Application.Customers;
using BankApi.Application.Reports;
using BankApi.Application.Transactions;
using Microsoft.Extensions.DependencyInjection;

namespace BankApi.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<ITransactionService, TransactionService>();
        services.AddScoped<IReportService, ReportService>();
        return services;
    }
}