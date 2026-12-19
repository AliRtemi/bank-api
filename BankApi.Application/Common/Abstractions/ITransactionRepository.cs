using BankApi.Domain.Entities;

namespace BankApi.Application.Common.Abstractions;

public interface ITransactionRepository : IBaseRepository<Transaction>
{
    Task<IReadOnlyList<Transaction>> GetByAccountIdAsync(Guid accountId, CancellationToken cancellationToken);
}
