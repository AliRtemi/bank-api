using MediatR;

namespace BankApi.Application.Accounts.Queries.GetCustomerAccounts;

public sealed record GetCustomerAccountsQuery(Guid CustomerId) : IRequest<IReadOnlyList<AccountResponse>>;