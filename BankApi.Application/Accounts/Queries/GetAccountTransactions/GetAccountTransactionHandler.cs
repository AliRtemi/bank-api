using BankApi.Application.Common.Abstractions;
using BankApi.Application.Common.Exceptions;
using MediatR;

namespace BankApi.Application.Accounts.Queries.GetAccountTransactions;

public sealed class GetAccountTransactionsHandler(
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : IRequestHandler<GetAccountTransactionsQuery, IReadOnlyList<TransactionDto>>
{
    public async Task<IReadOnlyList<TransactionDto>> Handle(
        GetAccountTransactionsQuery query, CancellationToken cancellationToken)
    {
        var account = await unitOfWork.Accounts.GetByIdAsync(query.AccountId, cancellationToken)
            ?? throw new NotFoundExceptions("Account", query.AccountId);

        if (!currentUser.IsAdmin && account.CustomerId != currentUser.CustomerId)
            throw new ForbiddenAccessException();

        return await unitOfWork.Accounts.GetTransactionsAsync(query.AccountId, cancellationToken);
    }
}