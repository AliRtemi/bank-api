using BankApi.Application.Common.Abstractions;
using BankApi.Application.Common.Exceptions;
using BankApi.Application.Transactions;

namespace BankApi.Application.Accounts.Queries.GetAccountTransactions;

public sealed class GetAccountTransactionsHandler(
    IAccountRepository accounts,
    IAccountQueries queries)
{
    public async Task<IReadOnlyList<TransactionResponse>> HandleAsync(
        GetAccountTransactionsQuery query, CancellationToken cancellationToken)
    {
        if (!await accounts.ExistsAsync(query.AccountId, cancellationToken))
        {
            throw new NotFoundExceptions("Account", query.AccountId);
        }

        return await queries.GetTransactionsAsync(query.AccountId, cancellationToken);
    }
}