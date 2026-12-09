using WebApplication1.Classes;
using System.Text.Json.Serialization;
using System.Reflection;
using Microsoft.OpenApi;
using WebApplication1.Services;
using WebApplication1.Exceptions;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Add Services to the container
builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Bank API",
        Version = "v1",
        Description = "Customers, accounts and money movements."
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    options.IncludeXmlComments(
        Path.Combine(AppContext.BaseDirectory, xmlFile),
        includeControllerXmlComments: true);
});

// 1\. Register ProblemDetails and ExceptionHandler services [12]
builder.Services.AddProblemDetails(); // Registers IProblemDetailsService [12]
builder.Services.AddExceptionHandler<BankExceptionHandler>(); // Registered as Singleton [12]
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<ITransactionService, TransactionService>();
builder.Services.AddScoped<IReportService, ReportService>();


// Register ICustomerService as Singleton so the in-memory list persists while testing
builder.Services.AddScoped<ICustomerService, CustomerService>();

var connectionString = builder.Configuration.GetConnectionString("BankDb")
    ?? throw new InvalidOperationException("Connection string 'BankDb' is missing.");

builder.Services.AddDbContext<BankDbContext>(options =>
{
    options.UseNpgsql(connectionString);
    if (builder.Environment.IsDevelopment())
    {
        options.EnableSensitiveDataLogging();
    }
});

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 2\. Configure Pipeline Execution Order (CRITICAL) [4, 13]
app.UseMiddleware<CorrelationIdMiddleware>(); // FIRST: Outer layer tracks timing &amp; headers [13]
app.UseExceptionHandler(); // SECOND: Wraps inner pipeline to catch errors [12, 13]

app.UseAuthorization();
app.MapControllers();

app.Run();
