using BankApi.Application.Common.Abstractions;
using MediatR;
using Microsoft.Extensions.Logging;

namespace BankApi.Application.Transfers.Commands.Transfer;

public sealed class TransferHandler(
    IAccountRepository accounts,
    IUnitOfWork unitOfWork,
    IClock clock,
    ILogger<TransferHandler> logger,
    IPublisher publisher,
    ICurrentUser currentUser) : IRequestHandler<TransferCommand, IReadOnlyList<TransactionDto>>
{
    public async Task<IReadOnlyList<TransactionDto>> Handle(
        TransferCommand cmd, CancellationToken cancellationToken)
    {
        if (cmd.FromAccountId == cmd.ToAccountId)
        {
            throw AppException.FailedPrecondition("Cannot transfer to the same account.");
        }

        var from = await accounts.GetByIdAsync(cmd.FromAccountId, cancellationToken)
            ?? throw AppException.NotFound($"Account '{cmd.FromAccountId}' was not found.");

        if (!currentUser.IsAdmin && from.CustomerId != currentUser.CustomerId)
            throw AppException.PermissionDenied();

        var to = await accounts.GetByIdAsync(cmd.ToAccountId, cancellationToken)
            ?? throw AppException.NotFound($"Account '{cmd.FromAccountId}' was not found.");

        var now = clock.UtcNow;
        var reference = string.IsNullOrWhiteSpace(cmd.Reference)
            ? $"TRF-{Guid.NewGuid().ToString("N")[..8]}"
            : cmd.Reference;

        var outTx = from.TransferOut(cmd.Amount, reference, now);
        var inTx = to.TransferIn(cmd.Amount, reference, now);

        unitOfWork.Transactions.Add(outTx);
        unitOfWork.Transactions.Add(inTx);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        await publisher.Publish(
            new TransferCompleted(from.Id, to.Id, cmd.Amount, reference, now),
            cancellationToken);

        logger.LogInformation(
            "Transferred {Amount} from {FromAccountId} to {ToAccountId} with reference {Reference}",
            cmd.Amount, cmd.FromAccountId, cmd.ToAccountId, reference);

        return [outTx.ToDto(), inTx.ToDto()];
    }
}