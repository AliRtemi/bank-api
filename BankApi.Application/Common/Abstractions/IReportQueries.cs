using BankApi.Application.Customers;
using BankApi.Application.Reports;

namespace BankApi.Application.Common.Abstractions;

public interface IReportQueries
{
    Task<AccountStatementResponse> GetStatementAsync(
        Guid accountId, StatementQuery query, CancellationToken cancellationToken);
    Task<IReadOnlyList<MonthlySummaryResponse>> GetMonthlySummaryAsync(
        Guid accountId, int year, CancellationToken cancellationToken);
    Task<IReadOnlyList<TopCustomerResponse>> GetTopCustomersAsync(
        CancellationToken cancellationToken);
    Task<PagedResponse<TransactionSearchLineResponse>> SearchTransactionsAsync(
        TransactionSearchQuery query, CancellationToken cancellationToken);
}
