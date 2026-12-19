using BankApi.Application.Common.Abstractions;
using BankApi.Application.Common.Exceptions;
using MediatR;
using Microsoft.Extensions.Logging;

namespace BankApi.Application.Accounts.Commands.Withdraw;

public sealed class WithdrawHandler(
    IUnitOfWork unitOfWork,
    IClock clock,
    ILogger<WithdrawHandler> logger,
    ICurrentUser currentUser) : IRequestHandler<WithdrawCommand, TransactionResponse>
{
    public async Task<TransactionResponse> Handle(
        WithdrawCommand cmd, CancellationToken cancellationToken)
    {
        var account = await unitOfWork.Accounts.GetByIdAsync(cmd.AccountId, cancellationToken)
            ?? throw new NotFoundExceptions("Account", cmd.AccountId);

        if (!currentUser.IsAdmin && account.CustomerId != currentUser.CustomerId)
            throw new ForbiddenAccessException();

        var tx = account.Withdraw(cmd.Amount, cmd.Reference, clock.UtcNow);
        unitOfWork.Transactions.Add(tx);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Withdrew {Amount} from account {AccountId}", cmd.Amount, cmd.AccountId);
        return tx.ToResponse();
    }
}