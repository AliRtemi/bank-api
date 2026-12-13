using BankApi.Application.Common.Abstractions;
using BankApi.Application.Common.Exceptions;
using BankApi.Application.Customers;
using BankApi.Application.Reports;
using BankApi.Domain.Entities;
using BankApi.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace BankApi.Infrastructure.Persistence.Repositories;

internal sealed class ReportQueries(BankDbContext db) : IReportQueries
{
    public async Task<AccountStatementResponse> GetStatementAsync(
        Guid accountId, StatementQuery query, CancellationToken cancellationToken)
    {
        if (!await db.Accounts.AnyAsync(a => a.Id == accountId, cancellationToken))
        {
            throw new NotFoundExceptions("Account", accountId);
        }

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

    public async Task<IReadOnlyList<MonthlySummaryResponse>> GetMonthlySummaryAsync(
        Guid accountId, int year, CancellationToken cancellationToken)
    {
        if (!await db.Accounts.AnyAsync(a => a.Id == accountId, cancellationToken))
        {
            throw new NotFoundExceptions("Account", accountId);
        }

        return await db.Transactions
            .AsNoTracking()
            .Where(tx => tx.AccountId == accountId && tx.CreatedAt.Year == year)
            .GroupBy(tx => new { tx.CreatedAt.Year, tx.CreatedAt.Month })
            .OrderBy(g => g.Key.Year)
            .ThenBy(g => g.Key.Month)
            .Select(g => new MonthlySummaryResponse(
                g.Key.Year,
                g.Key.Month,
                g.Sum(tx => tx.Type == TransactionType.Deposit || tx.Type == TransactionType.TransferIn
                    ? tx.Amount : 0m),
                g.Sum(tx => tx.Type == TransactionType.Withdrawal || tx.Type == TransactionType.TransferOut
                    ? tx.Amount : 0m),
                g.Count()))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TopCustomerResponse>> GetTopCustomersAsync(
        CancellationToken cancellationToken)
    {
        return await db.Customers
            .AsNoTracking()
            .OrderByDescending(c => c.Accounts.Sum(a => a.Balance))
            .Take(5)
            .Select(c => new TopCustomerResponse(
                c.Id,
                c.FullName,
                c.Accounts.Sum(a => a.Balance)))
            .ToListAsync(cancellationToken);
    }

    public async Task<PagedResponse<TransactionSearchLineResponse>> SearchTransactionsAsync(
        TransactionSearchQuery query, CancellationToken cancellationToken)
    {
        IQueryable<Transaction> q = db.Transactions.AsNoTracking();

        if (query.AccountId is not null)
            q = q.Where(tx => tx.AccountId == query.AccountId);

        if (query.Types is { Count: > 0 })
            q = q.Where(tx => query.Types.Contains(tx.Type));

        if (query.MinAmount is not null)
            q = q.Where(tx => tx.Amount >= query.MinAmount);

        if (query.MaxAmount is not null)
            q = q.Where(tx => tx.Amount <= query.MaxAmount);

        if (query.From is { } f)
        {
            var fromUtc = new DateTimeOffset(f.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero);
            q = q.Where(tx => tx.CreatedAt >= fromUtc);
        }

        if (query.To is { } t)
        {
            var toExclusiveUtc = new DateTimeOffset(t.AddDays(1).ToDateTime(TimeOnly.MinValue), TimeSpan.Zero);
            q = q.Where(tx => tx.CreatedAt < toExclusiveUtc);
        }

        if (!string.IsNullOrWhiteSpace(query.Text))
        {
            var pattern = $"%{query.Text.Trim()}%";
            q = q.Where(tx => tx.Reference != null && EF.Functions.ILike(tx.Reference, pattern));
        }

        var totalCount = await q.CountAsync(cancellationToken);

        var items = await q
            .OrderByDescending(tx => tx.CreatedAt)
            .ThenByDescending(tx => tx.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(tx => new TransactionSearchLineResponse(
                tx.Id,
                tx.AccountId,
                tx.Account.AccountNumber,
                tx.CreatedAt,
                tx.Type.ToString(),
                tx.Amount,
                tx.BalanceAfter,
                tx.Reference))
            .ToListAsync(cancellationToken);

        return new PagedResponse<TransactionSearchLineResponse>(items, query.Page, query.PageSize, totalCount);
    }
}