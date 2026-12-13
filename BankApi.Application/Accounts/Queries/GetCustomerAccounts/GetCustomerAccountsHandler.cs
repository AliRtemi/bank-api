using BankApi.Application.Common.Absteraction;
using BankApi.Application.Common.Exceptions;

namespace BankApi.Application.Accounts.Queries.GetCustomerAccounts;

public sealed class GetCustomerAccountsHandler(
    ICustomerRepository customers,
    IAccountQueries queries)
{
    public async Task<IReadOnlyList<AccountResponse>> HandleAsync(
        GetCustomerAccountsQuery query, CancellationToken cancellationToken)
    {
        if (!await customers.ExistsAsync(query.CustomerId, cancellationToken))
        {
            throw new NotFoundExceptions("Customer", query.CustomerId);
        }

        return await queries.GetByCustomerIdAsync(query.CustomerId, cancellationToken);
    }
}