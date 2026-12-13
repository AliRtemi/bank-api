using BankApi.Domain.Enums;
using MediatR;

namespace BankApi.Application.Accounts.Commands.OpenAccount;

public sealed record OpenAccountCommand(
    Guid CustomerId,
    AccountType Type,
    decimal OpeningDeposit) : IRequest<AccountResponse>;