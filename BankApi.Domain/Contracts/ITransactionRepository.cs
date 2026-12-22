using BankApi.Domain.Entities;

namespace BankApi.Domain.Contracts;

public interface ITransactionRepository : IBaseRepository<Transaction>
{
    Task<IReadOnlyList<Transaction>> GetByAccountIdAsync(Guid accountId, CancellationToken cancellationToken);
}
