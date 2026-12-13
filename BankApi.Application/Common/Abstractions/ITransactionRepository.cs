using BankApi.Domain.Entities;

namespace BankApi.Application.Common.Abstractions;

public interface ITransactionRepository
{
    void Add(Transaction transaction);
    Task<IReadOnlyList<Transaction>> GetByAccountIdAsync(Guid accountId, CancellationToken cancellationToken);
}
