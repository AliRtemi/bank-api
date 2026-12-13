using MediatR;
using Microsoft.Extensions.Logging;

namespace BankApi.Application.Transfers.Notifications;

public sealed record TransferCompleted(
    Guid FromAccountId,
    Guid ToAccountId,
    decimal Amount,
    string? Reference,
    DateTimeOffset CompletedAt) : INotification;

public sealed class WriteTransferAuditLog(ILogger<WriteTransferAuditLog> logger)
    : INotificationHandler<TransferCompleted>
{
    public Task Handle(TransferCompleted notification, CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "AUDIT transfer {Reference}: {Amount} from {From} to {To} at {CompletedAt}",
            notification.Reference,
            notification.Amount,
            notification.FromAccountId,
            notification.ToAccountId,
            notification.CompletedAt);

        return Task.CompletedTask;
    }
}