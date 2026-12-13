using BankApi.Application.Common.Abstractions;
using BankApi.Application.Common.Exceptions;
using BankApi.Application.Transactions;
using MediatR;

namespace BankApi.Application.Accounts.Queries.GetAccountTransactions;

public sealed class GetAccountTransactionsHandler(
    IAccountRepository accounts,
    IAccountQueries queries) : IRequestHandler<GetAccountTransactionsQuery, IReadOnlyList<TransactionResponse>>
{
    public async Task<IReadOnlyList<TransactionResponse>> Handle(
        GetAccountTransactionsQuery query, CancellationToken cancellationToken)
    {
        if (!await accounts.ExistsAsync(query.AccountId, cancellationToken))
        {
            throw new NotFoundExceptions("Account", query.AccountId);
        }

        return await queries.GetTransactionsAsync(query.AccountId, cancellationToken);
    }
}