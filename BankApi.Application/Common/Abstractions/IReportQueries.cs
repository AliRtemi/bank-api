using BankApi.Application.Customers;
using BankApi.Application.Reports;

namespace BankApi.Application.Common.Abstractions;

public interface IReportQueries
{
    Task<AccountStatementDto> GetStatementAsync(
        Guid accountId, StatementQuery query, CancellationToken cancellationToken);
    Task<IReadOnlyList<MonthlySummaryDto>> GetMonthlySummaryAsync(
        Guid accountId, int year, CancellationToken cancellationToken);
    Task<IReadOnlyList<TopCustomerDto>> GetTopCustomersAsync(
        CancellationToken cancellationToken);
    Task<PagedDto<TransactionSearchLineDto>> SearchTransactionsAsync(
        TransactionSearchQuery query, CancellationToken cancellationToken);
}
