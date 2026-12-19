using BankApi.Application.Common.Abstractions;
using BankApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BankApi.Infrastructure.Persistence.Repositories;

internal sealed class TransactionRepository(BankDbContext Db) : BaseRepository<Transaction>(Db), ITransactionRepository
{
    public async Task<IReadOnlyList<Transaction>> GetByAccountIdAsync(
        Guid accountId, CancellationToken cancellationToken) =>
        await Db.Transactions
            .AsNoTracking()
            .Where(t => t.AccountId == accountId)
            .OrderByDescending(t => t.CreatedAt)
            .ThenByDescending(t => t.Id)
            .ToListAsync(cancellationToken);
}