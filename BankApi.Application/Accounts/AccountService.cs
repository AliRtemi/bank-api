using BankApi.Application.Common.Absteraction;
using BankApi.Application.Common.Abstractions;
using BankApi.Application.Common.Exceptions;
using BankApi.Domain.Entities;

namespace BankApi.Application.Accounts;

public class AccountService(
    IAccountRepository accounts,
    ICustomerRepository customers,
    ITransactionRepository transactions,
    IUnitOfWork unitOfWork,
    IClock clock,
    IAccountNumberGenerator accountNumberGenerator) : IAccountService
{
    public async Task<AccountResponse> OpenAsync(
        Guid customerId, OpenAccountRequest request, CancellationToken cancellationToken)
    {
        if (!await customers.ExistsAsync(customerId, cancellationToken))
        {
            throw new NotFoundExceptions("Customer", customerId);
        }

        string accountNumber;
        do
        {
            accountNumber = accountNumberGenerator.Generate();
        }
        while (await accounts.AccountNumberExistsAsync(accountNumber, cancellationToken));

        var now = clock.UtcNow;
        var account = Account.Open(customerId, accountNumber, request.Type!.Value, now);
        accounts.Add(account);

        if (request.OpeningDeposit > 0m)
        {
            var openingTx = account.Deposit(request.OpeningDeposit, "Opening deposit", now);
            transactions.Add(openingTx);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return account.ToResponse();
    }

    public async Task<AccountResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var account = await accounts.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundExceptions("Account", id);

        return account.ToResponse();
    }

    public async Task<IReadOnlyList<AccountResponse>> GetByCustomerAsync(
        Guid customerId, CancellationToken cancellationToken)
    {
        if (!await customers.ExistsAsync(customerId, cancellationToken))
        {
            throw new NotFoundExceptions("Customer", customerId);
        }

        var list = await accounts.GetByCustomerIdAsync(customerId, cancellationToken);
        return list.Select(a => a.ToResponse()).ToList();
    }
}