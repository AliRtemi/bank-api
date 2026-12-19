using MediatR;

namespace BankApi.Domain.Notifications;

public sealed record TransferCompleted(
    Guid FromAccountId,
    Guid ToAccountId,
    decimal Amount,
    string? Reference,
    DateTimeOffset CompletedAt) : INotification;
