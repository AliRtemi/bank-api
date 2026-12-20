using System.ComponentModel.DataAnnotations;
using BankApi.Domain.Entities;
using BankApi.Domain.Enums;

namespace BankApi.Domain.Dtos;

public sealed class StatementQuery
{
    public DateOnly? From { get; init; }
    public DateOnly? To { get; init; }
    [Range(1, int.MaxValue)] public int Page { get; init; } = 1;
    [Range(1, 100)] public int PageSize { get; init; } = 20;
}

public sealed record StatementLineDto(
    DateTimeOffset CreatedAt,
    string Type,
    decimal amount,
    decimal BalanceAfter,
    string? Reference);

public sealed record AccountStatementDto(
    Guid AccountId,
    decimal OpeningBalance,
    PagedDto<StatementLineDto> Lines);

public sealed record MonthlySummaryDto(
    int Year,
    int Month,
    decimal TotalIn,
    decimal TotalOut,
    int Count);

public sealed record TopCustomerDto(
    Guid CustomerId,
    string FullName,
    decimal TotalBalance);

public sealed class TransactionSearchQuery
{
    public Guid? AccountId { get; init; }
    public List<TransactionType>? Types { get; init; }
    public decimal? MinAmount { get; init; }
    public decimal? MaxAmount { get; init; }
    public DateOnly? From { get; init; }
    public DateOnly? To { get; init; }
    public string? Text { get; init; }
    [Range(1, int.MaxValue)] public int Page { get; init; } = 1;
    [Range(1, 100)] public int PageSize { get; init; } = 20;
}

public sealed record TransactionSearchLineDto(
    Guid Id,
    Guid AccountId,
    string AccountNumber,
    DateTimeOffset CreatedAt,
    string Type,
    decimal Amount,
    decimal BalanceAfter,
    string? Reference);