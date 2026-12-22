using BankApi.Application.Common.Abstractions;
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
            ?? throw AppException.NotFound($"Account '{query.AccountId}' was not found.");

        if (!currentUser.IsAdmin && account.CustomerId != currentUser.CustomerId)
            throw AppException.PermissionDenied();

        return await unitOfWork.Accounts.GetTransactionsAsync(query.AccountId, cancellationToken);
    }
}