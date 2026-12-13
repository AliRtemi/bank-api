using BankApi.Application.Common.Abstractions;
using BankApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BankApi.Infrastructure.Persistence.Repositories;

internal sealed class TransactionRepository(BankDbContext db) : ITransactionRepository
{
    public void Add(Transaction transaction) => db.Transactions.Add(transaction);

    public async Task<IReadOnlyList<Transaction>> GetByAccountIdAsync(
        Guid accountId, CancellationToken cancellationToken) =>
        await db.Transactions
            .AsNoTracking()
            .Where(t => t.AccountId == accountId)
            .OrderByDescending(t => t.CreatedAt)
            .ThenByDescending(t => t.Id)
            .ToListAsync(cancellationToken);
}