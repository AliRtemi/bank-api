using BankApi.Application.Common.Abstractions;
using MediatR;

namespace BankApi.Application.Accounts.Queries.GetCustomerAccounts;

public sealed class GetCustomerAccountsHandler(
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : IRequestHandler<GetCustomerAccountsQuery, IReadOnlyList<AccountDto>>
{
    public async Task<IReadOnlyList<AccountDto>> Handle(
        GetCustomerAccountsQuery query, CancellationToken cancellationToken)
    {
        if (!currentUser.IsAdmin && query.CustomerId != currentUser.CustomerId)
            throw AppException.PermissionDenied();

        if (!await unitOfWork.Customers.ExistsAsync(query.CustomerId, cancellationToken))
        {
            throw AppException.NotFound($"Customer '{query.CustomerId}' was not found.");
        }

        return await unitOfWork.Accounts.GetDtosByCustomerIdAsync(query.CustomerId, cancellationToken);
    }
}