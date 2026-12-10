using System.ComponentModel.DataAnnotations;
using BankApi.Domain.Entities;
using BankApi.Domain.Enums;

namespace BankApi.Application.Transactions;

/// <summary>Money to deposit to or withdraw from an account.</summary>
public sealed record AmountRequest
{
    /// <summary>Positive amount with at most two decimal places.</summary>
    /// <example>150.00</example>
    [Range(typeof(decimal), "0.01", "1000000000")]
    public decimal Amount { get; init; }

    /// <summary>Optional text shown on the account statement.</summary>
    /// <example>Salary October</example>
    public string? Reference { get; init; }
}

public sealed record TransferRequest(
    [Required] Guid? FromAccountId,
    [Required] Guid? ToAccountId,
    [Range(typeof(decimal), "0.01", "1000000000")] decimal Amount,
    string? Reference);

public sealed record TransactionResponse(
    Guid Id,
    Guid AccountId,
    TransactionType Type,
    decimal Amount,
    decimal BalanceAfter,
    string? Reference,
    DateTimeOffset CreatedAt);

public static class TransactionMappings
{
    public static TransactionResponse ToResponse(this Transaction t) =>
        new(t.Id, t.AccountId, t.Type, t.Amount, t.BalanceAfter, t.Reference, t.CreatedAt);
}
