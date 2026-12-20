using BankApi.Application.Common.Abstractions;
using BankApi.Application.Customers;

namespace BankApi.Application.Reports;

public class ReportService(IReportQueries queries) : IReportService
{
    public Task<AccountStatementDto> GetStatementAsync(
        Guid accountId, StatementQuery query, CancellationToken cancellationToken) =>
        queries.GetStatementAsync(accountId, query, cancellationToken);

    public Task<IReadOnlyList<MonthlySummaryDto>> GetMonthlySummaryAsync(
        Guid accountId, int year, CancellationToken cancellationToken) =>
        queries.GetMonthlySummaryAsync(accountId, year, cancellationToken);

    public Task<IReadOnlyList<TopCustomerDto>> GetTopCustomersAsync(
        CancellationToken cancellationToken) =>
        queries.GetTopCustomersAsync(cancellationToken);

    public Task<PagedDto<TransactionSearchLineDto>> SearchTransactionsAsync(
        TransactionSearchQuery query, CancellationToken cancellationToken) =>
        queries.SearchTransactionsAsync(query, cancellationToken);
}