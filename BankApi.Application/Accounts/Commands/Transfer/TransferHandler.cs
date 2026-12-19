using BankApi.Application.Common.Abstractions;
using BankApi.Application.Common.Exceptions;
using MediatR;
using Microsoft.Extensions.Logging;

namespace BankApi.Application.Transfers.Commands.Transfer;

public sealed class TransferHandler(
    IAccountRepository accounts,
    IUnitOfWork unitOfWork,
    IClock clock,
    ILogger<TransferHandler> logger,
    IPublisher publisher,
    ICurrentUser currentUser) : IRequestHandler<TransferCommand, IReadOnlyList<TransactionResponse>>
{
    public async Task<IReadOnlyList<TransactionResponse>> Handle(
        TransferCommand cmd, CancellationToken cancellationToken)
    {
        if (cmd.FromAccountId == cmd.ToAccountId)
        {
            throw new BusinessRuleException("Cannot transfer to the same account.");
        }

        var from = await accounts.GetByIdAsync(cmd.FromAccountId, cancellationToken)
            ?? throw new NotFoundExceptions("Account", cmd.FromAccountId);

        if (!currentUser.IsAdmin && from.CustomerId != currentUser.CustomerId)
            throw new ForbiddenAccessException();

        var to = await accounts.GetByIdAsync(cmd.ToAccountId, cancellationToken)
            ?? throw new NotFoundExceptions("Account", cmd.ToAccountId);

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

        return [outTx.ToResponse(), inTx.ToResponse()];
    }
}