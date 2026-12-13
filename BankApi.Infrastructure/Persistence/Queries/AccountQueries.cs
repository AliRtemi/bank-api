using BankApi.Application.Accounts;
using BankApi.Application.Accounts.Queries;
using BankApi.Application.Customers;
using BankApi.Application.Reports;
using BankApi.Application.Transactions;
using BankApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BankApi.Infrastructure.Persistence.Queries;

internal sealed class AccountQueries(BankDbContext db) : IAccountQueries
{
    public Task<AccountResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        db.Accounts
            .AsNoTracking()
            .Where(a => a.Id == id)
            .Select(a => new AccountResponse(
                a.Id, a.AccountNumber, a.CustomerId, a.Type,
                a.Balance, a.Status, a.OpenedAt))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<AccountResponse>> GetByCustomerIdAsync(
        Guid customerId, CancellationToken cancellationToken) =>
        await db.Accounts
            .AsNoTracking()
            .Where(a => a.CustomerId == customerId)
            .OrderBy(a => a.OpenedAt)
            .Select(a => new AccountResponse(
                a.Id, a.AccountNumber, a.CustomerId, a.Type,
                a.Balance, a.Status, a.OpenedAt))
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<TransactionResponse>> GetTransactionsAsync(
        Guid accountId, CancellationToken cancellationToken) =>
        await db.Transactions
            .AsNoTracking()
            .Where(t => t.AccountId == accountId)
            .OrderByDescending(t => t.CreatedAt)
            .ThenByDescending(t => t.Id)
            .Select(t => new TransactionResponse(
                t.Id, t.AccountId, t.Type, t.Amount,
                t.BalanceAfter, t.Reference, t.CreatedAt))
            .ToListAsync(cancellationToken);

    public async Task<AccountStatementResponse> GetStatementAsync(
        Guid accountId, StatementQuery query, CancellationToken cancellationToken)
    {
        DateTimeOffset? fromUtc = query.From is { } f
            ? new DateTimeOffset(f.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero)
            : null;

        DateTimeOffset? toExclusiveUtc = query.To is { } t
            ? new DateTimeOffset(t.AddDays(1).ToDateTime(TimeOnly.MinValue), TimeSpan.Zero)
            : null;

        decimal openingBalance = 0m;
        if (fromUtc is not null)
        {
            openingBalance = await db.Transactions
                .AsNoTracking()
                .Where(tx => tx.AccountId == accountId && tx.CreatedAt < fromUtc)
                .OrderByDescending(tx => tx.CreatedAt)
                .ThenByDescending(tx => tx.Id)
                .Select(tx => tx.BalanceAfter)
                .FirstOrDefaultAsync(cancellationToken);
        }

        IQueryable<Transaction> q = db.Transactions
            .AsNoTracking()
            .Where(tx => tx.AccountId == accountId);

        if (fromUtc is not null)
            q = q.Where(tx => tx.CreatedAt >= fromUtc);

        if (toExclusiveUtc is not null)
            q = q.Where(tx => tx.CreatedAt < toExclusiveUtc);

        var totalCount = await q.CountAsync(cancellationToken);

        var items = await q
            .OrderByDescending(tx => tx.CreatedAt)
            .ThenByDescending(tx => tx.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(tx => new StatementLineResponse(
                tx.CreatedAt,
                tx.Type.ToString(),
                tx.Amount,
                tx.BalanceAfter,
                tx.Reference))
            .ToListAsync(cancellationToken);

        var page = new PagedResponse<StatementLineResponse>(items, query.Page, query.PageSize, totalCount);
        return new AccountStatementResponse(accountId, openingBalance, page);
    }
}