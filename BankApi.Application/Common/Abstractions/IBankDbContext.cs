using BankApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace BankApi.Application.Common.Absteraction;

public interface IBankDbContext
{
    DbSet<Customer> Customers { get; }
    DbSet<Account> Accounts { get; }
    DbSet<Transaction> Transactions { get; }
    DatabaseFacade Database {  get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}