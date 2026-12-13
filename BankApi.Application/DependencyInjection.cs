using BankApi.Application.Common.Behaviors;
using BankApi.Application.Customers;
using BankApi.Application.Reports;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace BankApi.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly);
            cfg.AddOpenBehavior(typeof(LoggingBehavior<,>));
            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });

        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IReportService, ReportService>();

        return services;
    }
}