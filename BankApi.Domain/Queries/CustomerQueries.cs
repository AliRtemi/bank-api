using BankApi.Domain.Dtos;
using MediatR;

namespace BankApi.Domain.Queries;

public sealed record GetCustomersQuery(CustomerQuery Filter) : IRequest<PagedDto<CustomerDto>>;
public sealed record GetCustomerByIdQuery(Guid Id) : IRequest<CustomerDto>;
public sealed record SearchCustomersByEmailDomainQuery(string EmailDomain) : IRequest<IReadOnlyList<CustomerDto>>;