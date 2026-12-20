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





    //From Account Queries
    public Task<AccountDto?> GetDtoByIdAsync(Guid id, CancellationToken cancellationToken) =>
        Db.Accounts
            .AsNoTracking()
            .Where(a => a.Id == id)
            .Select(a => new AccountDto(
                a.Id, a.AccountNumber, a.CustomerId, a.Type,
                a.Balance, a.Status, a.OpenedAt))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<AccountDto>> GetDtosByCustomerIdAsync(
        Guid customerId, CancellationToken cancellationToken) =>
        await Db.Accounts
            .AsNoTracking()
            .Where(a => a.CustomerId == customerId)
            .OrderBy(a => a.OpenedAt)
            .Select(a => new AccountDto(
                a.Id, a.AccountNumber, a.CustomerId, a.Type,
                a.Balance, a.Status, a.OpenedAt))
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<TransactionDto>> GetTransactionsAsync(
        Guid accountId, CancellationToken cancellationToken) =>
        await Db.Transactions
            .AsNoTracking()
            .Where(t => t.AccountId == accountId)
            .OrderByDescending(t => t.CreatedAt)
            .ThenByDescending(t => t.Id)
            .Select(t => new TransactionDto(
                t.Id, t.AccountId, t.Type, t.Amount,
                t.BalanceAfter, t.Reference, t.CreatedAt))
            .ToListAsync(cancellationToken);

    public async Task<AccountStatementDto> GetStatementAsync(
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
            openingBalance = await Db.Transactions
                .AsNoTracking()
                .Where(tx => tx.AccountId == accountId && tx.CreatedAt < fromUtc)
                .OrderByDescending(tx => tx.CreatedAt)
                .ThenByDescending(tx => tx.Id)
                .Select(tx => tx.BalanceAfter)
                .FirstOrDefaultAsync(cancellationToken);
        }

        IQueryable<Transaction> q = Db.Transactions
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
            .Select(tx => new StatementLineDto(
                tx.CreatedAt,
                tx.Type.ToString(),
                tx.Amount,
                tx.BalanceAfter,
                tx.Reference))
            .ToListAsync(cancellationToken);

        var page = new PagedDto<StatementLineDto>(items, query.Page, query.PageSize, totalCount);
        return new AccountStatementDto(accountId, openingBalance, page);
    }
}