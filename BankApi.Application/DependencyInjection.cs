using BankApi.Application.Accounts.Commands.Deposit;
using BankApi.Application.Accounts.Commands.OpenAccount;
using BankApi.Application.Accounts.Commands.Withdraw;
using BankApi.Application.Accounts.Queries.GetAccountById;
using BankApi.Application.Accounts.Queries.GetAccountStatement;
using BankApi.Application.Accounts.Queries.GetAccountTransactions;
using BankApi.Application.Accounts.Queries.GetCustomerAccounts;
using BankApi.Application.Customers;
using BankApi.Application.Reports;
using BankApi.Application.Transfers.Commands.Transfer;
using Microsoft.Extensions.DependencyInjection;

namespace BankApi.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IReportService, ReportService>();

        // Command handlers
        services.AddScoped<OpenAccountHandler>();
        services.AddScoped<DepositHandler>();
        services.AddScoped<WithdrawHandler>();
        services.AddScoped<TransferHandler>();

        // Query handlers
        services.AddScoped<GetAccountByIdHandler>();
        services.AddScoped<GetCustomerAccountsHandler>();
        services.AddScoped<GetAccountTransactionsHandler>();
        services.AddScoped<GetAccountStatementHandler>();

        return services;
    }
}