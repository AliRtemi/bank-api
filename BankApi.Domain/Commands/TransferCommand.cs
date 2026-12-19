using BankApi.Domain.Dtos;
using MediatR;

namespace BankApi.Domain.Commands;

public sealed record TransferCommand(
    Guid FromAccountId,
    Guid ToAccountId,
    decimal Amount,
    string? Reference) : IRequest<IReadOnlyList<TransactionResponse>>;