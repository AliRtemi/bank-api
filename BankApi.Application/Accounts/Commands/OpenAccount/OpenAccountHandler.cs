using BankApi.Application.Accounts.Commands.Deposit;
using BankApi.Application.Common.Absteraction;
using BankApi.Application.Common.Abstractions;
using BankApi.Application.Common.Exceptions;
using BankApi.Application.Transactions;
using BankApi.Domain.Entities;
using MediatR;

namespace BankApi.Application.Accounts.Commands.OpenAccount;

public sealed class OpenAccountHandler(
    IAccountRepository accounts,
    ICustomerRepository customers,
    ITransactionRepository transactions,
    IUnitOfWork unitOfWork,
    IClock clock,
    IAccountNumberGenerator accountNumberGenerator,
    ICurrentUser currentUser) : IRequestHandler<OpenAccountCommand, AccountResponse>
{
    public async Task<AccountResponse> Handle(
        OpenAccountCommand cmd, CancellationToken cancellationToken)
    {
        if (!currentUser.IsAdmin && cmd.CustomerId != currentUser.CustomerId)
            throw new ForbiddenAccessException();

        if (!await customers.ExistsAsync(cmd.CustomerId, cancellationToken))
        {
            throw new NotFoundExceptions("Customer", cmd.CustomerId);
        }

        string accountNumber;
        do
        {
            accountNumber = accountNumberGenerator.Generate();
        }
        while (await accounts.AccountNumberExistsAsync(accountNumber, cancellationToken));

        var now = clock.UtcNow;
        var account = Account.Open(cmd.CustomerId, accountNumber, cmd.Type, now);
        accounts.Add(account);

        if (cmd.OpeningDeposit > 0m)
        {
            var openingTx = account.Deposit(cmd.OpeningDeposit, "Opening deposit", now);
            transactions.Add(openingTx);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return account.ToResponse();
    }
}