using BankApi.Application.Common.Abstractions;
using BankApi.Application.Common.Exceptions;
using BankApi.Application.Transactions;
using MediatR;
using Microsoft.Extensions.Logging;

namespace BankApi.Application.Accounts.Commands.Deposit;

public sealed class DepositHandler(
    IAccountRepository accounts,
    ITransactionRepository transactions,
    IUnitOfWork unitOfWork,
    IClock clock,
    ILogger<DepositHandler> logger,
    ICurrentUser currentUser) : IRequestHandler<DepositCommand, TransactionResponse>
{
    public async Task<TransactionResponse> Handle(
        DepositCommand cmd, CancellationToken cancellationToken)
    {
        var account = await accounts.GetByIdAsync(cmd.AccountId, cancellationToken)
            ?? throw new NotFoundExceptions("Account", cmd.AccountId);

        if (!currentUser.IsAdmin && account.CustomerId != currentUser.CustomerId)
            throw new ForbiddenAccessException();

        var tx = account.Deposit(cmd.Amount, cmd.Reference, clock.UtcNow);
        transactions.Add(tx);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Deposited {Amount} to account {AccountId}", cmd.Amount, cmd.AccountId);
        return tx.ToResponse();
    }
}