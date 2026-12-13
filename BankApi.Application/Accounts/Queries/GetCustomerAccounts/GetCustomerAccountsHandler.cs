using BankApi.Application.Common.Absteraction;
using BankApi.Application.Common.Exceptions;
using MediatR;

namespace BankApi.Application.Accounts.Queries.GetCustomerAccounts;

public sealed class GetCustomerAccountsHandler(
    ICustomerRepository customers,
    IAccountQueries queries) : IRequestHandler<GetCustomerAccountsQuery, IReadOnlyList<AccountResponse>>
{
    public async Task<IReadOnlyList<AccountResponse>> Handle(
        GetCustomerAccountsQuery query, CancellationToken cancellationToken)
    {
        if (!await customers.ExistsAsync(query.CustomerId, cancellationToken))
        {
            throw new NotFoundExceptions("Customer", query.CustomerId);
        }

        return await queries.GetByCustomerIdAsync(query.CustomerId, cancellationToken);
    }
}