using BankApi.Domain.Dtos;
using BankApi.Domain.Entities;

namespace BankApi.Domain.Contracts;

public interface ICustomerRepository : IBaseRepository<Customer>
{
    Task<bool> HasAccountsAsync(Guid id, CancellationToken cancellationToken);
    Task<(IReadOnlyList<Customer> Items, int TotalCount)> GetPageAsync(
        CustomerQuery query, CancellationToken cancellationToken);
    Task<IReadOnlyList<Customer>> SearchByEmailDomainAsync(
        string emailDomain, CancellationToken cancellationToken);
}