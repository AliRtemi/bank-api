using BankApi.Application.Accounts.Commands.Deposit;
using BankApi.Application.Common.Abstractions;
using BankApi.Application.Common.Exceptions;
using BankApi.Application.Transactions;
using MediatR;
using Microsoft.Extensions.Logging;

namespace BankApi.Application.Accounts.Commands.Withdraw;

public sealed class WithdrawHandler(
    IAccountRepository accounts,
    ITransactionRepository transactions,
    IUnitOfWork unitOfWork,
    IClock clock,
    ILogger<WithdrawHandler> logger,
    ICurrentUser currentUser) : IRequestHandler<WithdrawCommand, TransactionResponse>
{
    public async Task<TransactionResponse> Handle(
        WithdrawCommand cmd, CancellationToken cancellationToken)
    {
        var account = await accounts.GetByIdAsync(cmd.AccountId, cancellationToken)
            ?? throw new NotFoundExceptions("Account", cmd.AccountId);

        if (!currentUser.IsAdmin && account.CustomerId != currentUser.CustomerId)
            throw new ForbiddenAccessException();

        var tx = account.Withdraw(cmd.Amount, cmd.Reference, clock.UtcNow);
        transactions.Add(tx);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Withdrew {Amount} from account {AccountId}", cmd.Amount, cmd.AccountId);
        return tx.ToResponse();
    }
}