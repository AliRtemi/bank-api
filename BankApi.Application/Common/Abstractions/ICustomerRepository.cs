using BankApi.Application.Customers;
using BankApi.Domain.Entities;

namespace BankApi.Application.Common.Absteraction;

public interface ICustomerRepository
{
    Task<Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken);
    Task<bool> HasAccountsAsync(Guid id, CancellationToken cancellationToken);
    Task<(IReadOnlyList<Customer> Items, int TotalCount)> GetPageAsync(
        CustomerQuery query, CancellationToken cancellationToken);
    Task<IReadOnlyList<Customer>> SearchByEmailDomainAsync(
        string emailDomain, CancellationToken cancellationToken);
    void Add(Customer customer);
    void Remove(Customer customer);
}