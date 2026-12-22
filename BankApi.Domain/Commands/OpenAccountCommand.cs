using System.Text.Json.Serialization;
using BankApi.Domain.Dtos;
using BankApi.Domain.Enums;
using MediatR;

namespace BankApi.Domain.Commands;

public sealed record OpenAccountCommand(
    [property: JsonIgnore] Guid CustomerId,
    AccountType Type,
    decimal OpeningDeposit) : IRequest<AccountDto>;