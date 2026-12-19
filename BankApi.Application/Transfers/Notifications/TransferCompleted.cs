using MediatR;
using Microsoft.Extensions.Logging;
using BankApi.Domain.Notifications;

namespace BankApi.Application.Transfers.Notifications;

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