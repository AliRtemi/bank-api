using BankApi.Domain.Enums;
using MediatR;
using BankApi.Domain.Dtos;

namespace BankApi.Domain.Commands;

public sealed record OpenAccountCommand(
    Guid CustomerId,
    AccountType Type,
    decimal OpeningDeposit) : IRequest<AccountResponse>;