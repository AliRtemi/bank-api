using BankApi.Domain.Entities;

namespace BankApi.Application.Common.Abstractions;

public interface IAccountRepository : IBaseRepository<Account>
{
    Task<IReadOnlyList<Account>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken);
    Task<bool> AccountNumberExistsAsync(string accountNumber, CancellationToken cancellationToken);
}
