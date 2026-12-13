using BankApi.Domain.Enums;

namespace BankApi.Application.Accounts.Commands.OpenAccount;

public sealed record OpenAccountCommand(
    Guid CustomerId,
    AccountType Type,
    decimal OpeningDeposit);