using BankApi.Application.Common.Absteraction;
using BankApi.Application.Common.Abstractions;
using BankApi.Application.Common.Exceptions;
using MediatR;

namespace BankApi.Application.Accounts.Queries.GetCustomerAccounts;

public sealed class GetCustomerAccountsHandler(
    ICustomerRepository customers,
    IAccountQueries queries,
    ICurrentUser currentUser) : IRequestHandler<GetCustomerAccountsQuery, IReadOnlyList<AccountResponse>>
{
    public async Task<IReadOnlyList<AccountResponse>> Handle(
        GetCustomerAccountsQuery query, CancellationToken cancellationToken)
    {
        if (!currentUser.IsAdmin && query.CustomerId != currentUser.CustomerId)
            throw new ForbiddenAccessException();

        if (!await customers.ExistsAsync(query.CustomerId, cancellationToken))
        {
            throw new NotFoundExceptions("Customer", query.CustomerId);
        }

        return await queries.GetByCustomerIdAsync(query.CustomerId, cancellationToken);
    }
}