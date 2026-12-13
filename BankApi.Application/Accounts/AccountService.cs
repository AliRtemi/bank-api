using BankApi.Application.Common.Absteraction;
using BankApi.Application.Common.Abstractions;
using BankApi.Application.Common.Exceptions;
using BankApi.Domain.Entities;
using BankApi.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace BankApi.Application.Accounts;

public class AccountService(IBankDbContext db, IClock clock, IAccountNumberGenerator accountNumberGenerator) : IAccountService
{
    public async Task<AccountResponse> OpenAsync(
        Guid customerId, OpenAccountRequest request, CancellationToken cancellationToken)
    {
        if (!await db.Customers.AnyAsync(c => c.Id == customerId, cancellationToken))
        {
            throw new NotFoundExceptions("Customer", customerId);
        }

        string accountNumber;
        do
        {
            accountNumber = accountNumberGenerator.Generate();
        }
        while (await db.Accounts.AnyAsync(a => a.AccountNumber == accountNumber, cancellationToken));

        var now = clock.UtcNow;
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
            ?? throw new NotFoundExceptions("Account", id);
    }

    public async Task<IReadOnlyList<AccountResponse>> GetByCustomerAsync(
        Guid customerId, CancellationToken cancellationToken)
    {
        if (!await db.Customers.AnyAsync(c => c.Id == customerId, cancellationToken))
        {
            throw new NotFoundExceptions("Customer", customerId);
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