using BankApi.Application.Transactions;
using MediatR;

namespace BankApi.Application.Transfers.Commands.Transfer;

public sealed record TransferCommand(
    Guid FromAccountId,
    Guid ToAccountId,
    decimal Amount,
    string? Reference) : IRequest<IReadOnlyList<TransactionResponse>>;