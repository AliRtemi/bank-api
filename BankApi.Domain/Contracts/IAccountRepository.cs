using BankApi.Domain.Entities;
using BankApi.Domain.Dtos;

namespace BankApi.Domain.Contracts;

public interface IAccountRepository : IBaseRepository<Account>
{
    Task<IReadOnlyList<Account>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken);
    Task<bool> AccountNumberExistsAsync(string accountNumber, CancellationToken cancellationToken);

    Task<AccountDto?> GetDtoByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<AccountDto>> GetDtosByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken);
    Task<IReadOnlyList<TransactionDto>> GetTransactionsAsync(Guid accountId, CancellationToken cancellationToken);
    Task<AccountStatementDto> GetStatementAsync(Guid accountId, StatementQuery query, CancellationToken cancellationToken);
}