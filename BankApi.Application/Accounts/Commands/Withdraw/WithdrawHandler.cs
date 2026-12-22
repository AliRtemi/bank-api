using BankApi.Application.Common.Abstractions;
using MediatR;
using Microsoft.Extensions.Logging;

namespace BankApi.Application.Accounts.Commands.Withdraw;

public sealed class WithdrawHandler(
    IUnitOfWork unitOfWork,
    IClock clock,
    ILogger<WithdrawHandler> logger,
    ICurrentUser currentUser) : IRequestHandler<WithdrawCommand, TransactionDto>
{
    public async Task<TransactionDto> Handle(
        WithdrawCommand cmd, CancellationToken cancellationToken)
    {
        var account = await unitOfWork.Accounts.GetByIdAsync(cmd.AccountId, cancellationToken)
            ?? throw AppException.NotFound($"Account '{cmd.AccountId}' was not found.");

        if (!currentUser.IsAdmin && account.CustomerId != currentUser.CustomerId)
            throw AppException.PermissionDenied();

        var tx = account.Withdraw(cmd.Amount, cmd.Reference, clock.UtcNow);
        unitOfWork.Transactions.Add(tx);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Withdrew {Amount} from account {AccountId}", cmd.Amount, cmd.AccountId);
        return tx.ToDto();
    }
}