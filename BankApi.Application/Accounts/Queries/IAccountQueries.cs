using BankApi.Application.Reports;
using BankApi.Application.Transactions;

namespace BankApi.Application.Accounts.Queries;

public interface IAccountQueries
{
    Task<AccountResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<AccountResponse>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken);
    Task<IReadOnlyList<TransactionResponse>> GetTransactionsAsync(Guid accountId, CancellationToken cancellationToken);
    Task<AccountStatementResponse> GetStatementAsync(
        Guid accountId, StatementQuery query, CancellationToken cancellationToken);
}