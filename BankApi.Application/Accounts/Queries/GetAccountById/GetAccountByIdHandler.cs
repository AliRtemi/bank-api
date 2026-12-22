using BankApi.Application.Common.Abstractions;
using MediatR;

namespace BankApi.Application.Accounts.Queries.GetAccountById;

public sealed class GetAccountByIdHandler(IUnitOfWork unitOfWork, ICurrentUser currentUser) : IRequestHandler<GetAccountByIdQuery, AccountDto>
{
    public async Task<AccountDto> Handle(
    GetAccountByIdQuery query, CancellationToken cancellationToken)
    {
        var account = await unitOfWork.Accounts.GetDtoByIdAsync(query.AccountId, cancellationToken)
            ?? throw AppException.NotFound($"Account '{query.AccountId}' was not found.");

        if (!currentUser.IsAdmin && account.CustomerId != currentUser.CustomerId)
            throw AppException.PermissionDenied();

        return account;
    }
}