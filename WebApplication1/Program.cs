using System.Reflection;
using System.Text;
using System.Text.Json.Serialization;
using BankApi.Application;
using BankApi.Application.Common.Abstractions;
using BankApi.Application.Common.Options;
using BankApi.Domain.Entities;
using BankApi.Domain.Enums;
using BankApi.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using WebApplication1.Auth;
using WebApplication1.Exceptions;
using WebApplication1.MiddleWare;
using FluentValidation;

var builder = WebApplication.CreateBuilder(args);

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

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Paste the access token from POST /api/auth/login"
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    options.IncludeXmlComments(
        Path.Combine(AppContext.BaseDirectory, xmlFile),
        includeControllerXmlComments: true);
});

builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration, builder.Environment.IsDevelopment());

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, CurrentUser>();

var jwt = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
    ?? throw new InvalidOperationException("Jwt configuration section is missing.");

if (string.IsNullOrWhiteSpace(jwt.SigningKey) || Encoding.UTF8.GetByteCount(jwt.SigningKey) < 32)
{
    throw new InvalidOperationException("Jwt:SigningKey must be configured in user-secrets and be at least 32 bytes.");
}

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SigningKey)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });

builder.Services.AddAuthorization();


builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ValidationExceptionHandler>();
builder.Services.AddExceptionHandler<BankExceptionHandler>();

builder.Services.Configure<BankOptions>(
    builder.Configuration.GetSection(BankOptions.SectionName));

var app = builder.Build();

// Seed one default Admin user in Development if not already present
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var passwords = scope.ServiceProvider.GetRequiredService<IPasswordService>();
    var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

    if (!await uow.Users.EmailExistsAsync("admin@bank.local", CancellationToken.None))
    {
        var admin = new User
        {
            Id = Guid.NewGuid(),
            Email = "admin@bank.local",
            Role = UserRole.Admin
        };
        admin.PasswordHash = passwords.Hash(admin, "Admin-Pass-2026!");
        uow.Users.Add(admin);
        await uow.SaveChangesAsync(CancellationToken.None);
    }
}

app.UseMiddleware<CorrelationIdMiddleware>();
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication(); // MUST be before UseAuthorization!
app.UseAuthorization();
app.MapControllers();

app.Run();