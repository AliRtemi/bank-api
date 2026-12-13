using BankApi.Application.Common.Absteraction;
using BankApi.Application.Common.Abstractions;
using BankApi.Domain.Entities;
using BankApi.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace BankApi.Infrastructure.Persistence;

public class BankDbContext(DbContextOptions<BankDbContext> options)
    : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BankDbContext).Assembly);
    }
}
