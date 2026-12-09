using Microsoft.EntityFrameworkCore;
using WebApplication1.Classes;
using WebApplication1.Exceptions;
using WebApplication1.Infrastructure.Persistence;
using BankApi.Domain.Entities;
using BankApi.Domain.Enums;

namespace WebApplication1.Services;

public class AccountService(BankDbContext db) : IAccountService
{
    public async Task<AccountResponse> OpenAsync(
        Guid customerId, OpenAccountRequest request, CancellationToken cancellationToken)
    {
        if (!await db.Customers.AnyAsync(c => c.Id == customerId, cancellationToken))
        {
            throw new NotFoundException("Customer", customerId);
        }

        string accountNumber;
        do
        {
            accountNumber = Random.Shared.NextInt64(100_000_000_000, 999_999_999_999).ToString();
        }
        while (await db.Accounts.AnyAsync(a => a.AccountNumber == accountNumber, cancellationToken));

        var now = DateTimeOffset.UtcNow;
        var account = Account.Open(customerId, accountNumber, request.Type!.Value, now);
        db.Accounts.Add(account);

        if (request.OpeningDeposit > 0m)
        {
            var openingTx = account.Deposit(request.OpeningDeposit, "Opening deposit", now);
            db.Transactions.Add(openingTx);
        }

        await db.SaveChangesAsync(cancellationToken);
        return account.ToResponse();
    }

    public async Task<AccountResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await db.Accounts
            .Where(a => a.Id == id)
            .Select(a => new AccountResponse(
                a.Id, a.AccountNumber, a.CustomerId, a.Type,
                a.Balance, a.Status, a.OpenedAt))
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException("Account", id);
    }

    public async Task<IReadOnlyList<AccountResponse>> GetByCustomerAsync(
        Guid customerId, CancellationToken cancellationToken)
    {
        if (!await db.Customers.AnyAsync(c => c.Id == customerId, cancellationToken))
        {
            throw new NotFoundException("Customer", customerId);
        }

        return await db.Accounts
            .Where(a => a.CustomerId == customerId)
            .OrderBy(a => a.OpenedAt)
            .Select(a => new AccountResponse(
                a.Id, a.AccountNumber, a.CustomerId, a.Type,
                a.Balance, a.Status, a.OpenedAt))
            .ToListAsync(cancellationToken);
    }
}