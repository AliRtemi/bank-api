using WebApplication1.Classes;

namespace WebApplication1.Services;

public interface IAccountService
{
    Task<AccountResponse> OpenAsync(Guid customerId, OpenAccountRequest request, CancellationToken cancellationToken);
    Task<AccountResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<AccountResponse>> GetByCustomerAsync(Guid customerId, CancellationToken cancellationToken);
}
