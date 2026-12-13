using BankApi.Application.Common.Abstractions;
using BankApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BankApi.Infrastructure.Persistence.Repositories;

internal sealed class AccountRepository(BankDbContext db) : IAccountRepository
{
    public Task<Account?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        db.Accounts.FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

    public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken) =>
        db.Accounts.AnyAsync(a => a.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Account>> GetByCustomerIdAsync(
        Guid customerId, CancellationToken cancellationToken) =>
        await db.Accounts
            .AsNoTracking()
            .Where(a => a.CustomerId == customerId)
            .OrderBy(a => a.OpenedAt)
            .ToListAsync(cancellationToken);

    public Task<bool> AccountNumberExistsAsync(string accountNumber, CancellationToken cancellationToken) =>
        db.Accounts.AnyAsync(a => a.AccountNumber == accountNumber, cancellationToken);

    public void Add(Account account) => db.Accounts.Add(account);
}