using WebApplication1.Classes;

namespace WebApplication1.Services;

public interface ICustomerService
{
    Task<PagedResponse<CustomerResponse>> GetPageAsync(CustomerQuery query, CancellationToken cancellationToken);
    Task<CustomerResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<CustomerResponse> CreateAsync(CreateCustomerRequest request, CancellationToken cancellationToken);
    Task UpdateAsync(Guid id, UpdateCustomerRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<CustomerResponse>> SearchByEmailDomainAsync(string emailDomain, CancellationToken cancellationToken);
}
