using BankApi.Application.Transactions;
using MediatR;

namespace BankApi.Application.Accounts.Queries.GetAccountTransactions;

public sealed record GetAccountTransactionsQuery(Guid AccountId) : IRequest<IReadOnlyList<TransactionResponse>>;