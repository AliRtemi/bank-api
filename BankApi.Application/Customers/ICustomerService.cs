namespace BankApi.Application.Customers;

public interface ICustomerService
{
    Task<PagedDto<CustomerDto>> GetPageAsync(CustomerQuery query, CancellationToken cancellationToken);
    Task<CustomerDto> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<CustomerDto> CreateAsync(CreateCustomerRequest request, CancellationToken cancellationToken);
    Task UpdateAsync(Guid id, UpdateCustomerRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<CustomerDto>> SearchByEmailDomainAsync(string emailDomain, CancellationToken cancellationToken);
}
