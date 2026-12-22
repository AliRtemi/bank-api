using BankApi.Application.Common.Abstractions;
using BankApi.Domain.Entities;
using MediatR;

namespace BankApi.Application.Accounts.Commands.OpenAccount;

public sealed class OpenAccountHandler(
    IAccountRepository accounts,
    ICustomerRepository customers,
    IUnitOfWork unitOfWork,
    IClock clock,
    IAccountNumberGenerator accountNumberGenerator,
    ICurrentUser currentUser) : IRequestHandler<OpenAccountCommand, AccountDto>
{
    public async Task<AccountDto> Handle(
        OpenAccountCommand cmd, CancellationToken cancellationToken)
    {
        if (!currentUser.IsAdmin && cmd.CustomerId != currentUser.CustomerId)
            throw AppException.PermissionDenied();

        if (!await customers.ExistsAsync(cmd.CustomerId, cancellationToken))
        {
            throw AppException.NotFound($"Customer '{cmd.CustomerId}' was not found.");
        }

        string accountNumber;
        do
        {
            accountNumber = accountNumberGenerator.Generate();
        }
        while (await accounts.AccountNumberExistsAsync(accountNumber, cancellationToken));

        var now = clock.UtcNow;
        var account = Account.Open(cmd.CustomerId, accountNumber, cmd.Type!.Value, now);
        accounts.Add(account);

        if (cmd.OpeningDeposit > 0m)
        {
            var openingTx = account.Deposit(cmd.OpeningDeposit, "Opening deposit", now);
            unitOfWork.Transactions.Add(openingTx);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return account.ToDto();
    }
}