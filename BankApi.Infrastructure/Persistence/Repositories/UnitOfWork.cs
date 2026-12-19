using BankApi.Application.Common.Absteraction;
using BankApi.Application.Common.Abstractions;
using BankApi.Application.Common.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace BankApi.Infrastructure.Persistence.Repositories;

internal sealed class UnitOfWork(BankDbContext db) : IUnitOfWork
{
    public ICustomerRepository Customers { get; } = new CustomerRepository(db);
    public IAccountRepository Accounts { get; } = new AccountRepository(db);
    public ITransactionRepository Transactions { get; } = new TransactionRepository(db);
    public IUserRepository Users { get; } = new UserRepository(db);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            throw new ConcurrencyException("The account was changed by another request. Please try again.", ex);
        }
    }
}