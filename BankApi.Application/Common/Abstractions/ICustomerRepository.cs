using BankApi.Application.Common.Abstractions;
using BankApi.Application.Customers;
using BankApi.Domain.Dtos;
using BankApi.Domain.Entities;

namespace BankApi.Application.Common.Absteraction;

public interface ICustomerRepository : IBaseRepository<Customer>
{
    Task<bool> HasAccountsAsync(Guid id, CancellationToken cancellationToken);
    Task<(IReadOnlyList<Customer> Items, int TotalCount)> GetPageAsync(
        CustomerQuery query, CancellationToken cancellationToken);
    Task<IReadOnlyList<Customer>> SearchByEmailDomainAsync(
        string emailDomain, CancellationToken cancellationToken);
}