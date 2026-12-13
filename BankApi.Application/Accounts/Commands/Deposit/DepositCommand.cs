namespace BankApi.Application.Accounts.Commands.Deposit;

public sealed record DepositCommand(Guid AccountId, decimal Amount, string? Reference);