using System.Text.Json.Serialization;
using BankApi.Domain.Dtos;
using MediatR;

namespace BankApi.Domain.Commands;

public sealed record WithdrawCommand(
    [property: JsonIgnore] Guid AccountId, 
    decimal Amount, 
    string? Reference) : IRequest<TransactionDto>;