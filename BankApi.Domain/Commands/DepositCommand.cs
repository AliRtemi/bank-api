using MediatR;
using BankApi.Domain.Dtos;

namespace BankApi.Domain.Commands;

public sealed record DepositCommand(Guid AccountId, decimal Amount, string? Reference) : IRequest<TransactionResponse>;