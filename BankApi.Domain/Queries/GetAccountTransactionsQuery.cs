using BankApi.Domain.Dtos;
using MediatR;

namespace BankApi.Domain.Queries;

public sealed record GetAccountTransactionsQuery(Guid AccountId) : IRequest<IReadOnlyList<TransactionResponse>>;