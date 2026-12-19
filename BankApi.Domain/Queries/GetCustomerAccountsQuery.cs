using MediatR;
using BankApi.Domain.Dtos;

namespace BankApi.Domain.Queries;

public sealed record GetCustomerAccountsQuery(Guid CustomerId) : IRequest<IReadOnlyList<AccountResponse>>;