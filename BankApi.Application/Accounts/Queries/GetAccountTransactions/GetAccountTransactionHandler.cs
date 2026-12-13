using BankApi.Application.Common.Abstractions;
using BankApi.Application.Common.Exceptions;
using BankApi.Application.Transactions;
using MediatR;

namespace BankApi.Application.Accounts.Queries.GetAccountTransactions;

public sealed class GetAccountTransactionsHandler(
    IAccountRepository accounts,
    IAccountQueries queries,
    ICurrentUser currentUser) : IRequestHandler<GetAccountTransactionsQuery, IReadOnlyList<TransactionResponse>>
{
    public async Task<IReadOnlyList<TransactionResponse>> Handle(
        GetAccountTransactionsQuery query, CancellationToken cancellationToken)
    {
        var account = await accounts.GetByIdAsync(query.AccountId, cancellationToken)
            ?? throw new NotFoundExceptions("Account", query.AccountId);

        if (!currentUser.IsAdmin && account.CustomerId != currentUser.CustomerId)
            throw new ForbiddenAccessException();

        return await queries.GetTransactionsAsync(query.AccountId, cancellationToken);
    }
}