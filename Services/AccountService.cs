using Microsoft.EntityFrameworkCore;
using WebApplication1.Classes;
using WebApplication1.Exceptions;
using WebApplication1.Infrastructure.Persistence;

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

        var account = new Account
        {
            Id = Guid.NewGuid(),
            AccountNumber = accountNumber,
            CustomerId = customerId,
            Type = request.Type!.Value,
            Balance = request.OpeningDeposit,
            Status = AccountStatus.Active,
            OpenedAt = DateTimeOffset.UtcNow
        };

        db.Accounts.Add(account);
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