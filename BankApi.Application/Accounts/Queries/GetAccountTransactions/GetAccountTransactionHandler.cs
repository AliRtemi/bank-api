using BankApi.Application.Common.Abstractions;
using BankApi.Application.Common.Exceptions;
using MediatR;

namespace BankApi.Application.Accounts.Queries.GetAccountTransactions;

public sealed class GetAccountTransactionsHandler(
    IAccountQueries queries,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : IRequestHandler<GetAccountTransactionsQuery, IReadOnlyList<TransactionResponse>>
{
    public async Task<IReadOnlyList<TransactionResponse>> Handle(
        GetAccountTransactionsQuery query, CancellationToken cancellationToken)
    {
        var account = await unitOfWork.Accounts.GetByIdAsync(query.AccountId, cancellationToken)
            ?? throw new NotFoundExceptions("Account", query.AccountId);

        if (!currentUser.IsAdmin && account.CustomerId != currentUser.CustomerId)
            throw new ForbiddenAccessException();

        return await queries.GetTransactionsAsync(query.AccountId, cancellationToken);
    }
}