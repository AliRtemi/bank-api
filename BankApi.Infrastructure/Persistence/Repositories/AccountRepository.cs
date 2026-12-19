using BankApi.Application.Common.Abstractions;
using BankApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BankApi.Infrastructure.Persistence.Repositories;

internal sealed class AccountRepository(BankDbContext Db) : BaseRepository<Account>(Db), IAccountRepository
{
    public async Task<IReadOnlyList<Account>> GetByCustomerIdAsync(
        Guid customerId, CancellationToken cancellationToken) =>
        await Db.Accounts
            .AsNoTracking()
            .Where(a => a.CustomerId == customerId)
            .OrderBy(a => a.OpenedAt)
            .ToListAsync(cancellationToken);

    public Task<bool> AccountNumberExistsAsync(string accountNumber, CancellationToken cancellationToken) =>
        Db.Accounts.AnyAsync(a => a.AccountNumber == accountNumber, cancellationToken);
}