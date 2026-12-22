using BankApi.Application.Common.Abstractions;
using MediatR;

namespace BankApi.Application.Accounts.Queries.GetAccountStatement;

public sealed class GetAccountStatementHandler(
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : IRequestHandler<GetAccountStatementQuery, AccountStatementDto>
{
    public async Task<AccountStatementDto> Handle(
        GetAccountStatementQuery query, CancellationToken cancellationToken)
    {
        var account = await unitOfWork.Accounts.GetByIdAsync(query.AccountId, cancellationToken)
            ?? throw AppException.NotFound($"Account '{query.AccountId}' was not found.");

        if (!currentUser.IsAdmin && account.CustomerId != currentUser.CustomerId)
            throw AppException.PermissionDenied();

        return await unitOfWork.Accounts.GetStatementAsync(query.AccountId, query.Filter, cancellationToken);
    }
}