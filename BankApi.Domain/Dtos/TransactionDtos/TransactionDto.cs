using BankApi.Domain.Entities;
using BankApi.Domain.Enums;

namespace BankApi.Domain.Dtos;

public sealed record TransactionDto(
    Guid Id,
    Guid AccountId,
    TransactionType Type,
    decimal Amount,
    decimal BalanceAfter,
    string? Reference,
    DateTimeOffset CreatedAt);

public static class TransactionMappings
{
    public static TransactionDto ToDto(this Transaction t) =>
        new(t.Id, t.AccountId, t.Type, t.Amount, t.BalanceAfter, t.Reference, t.CreatedAt);
}
