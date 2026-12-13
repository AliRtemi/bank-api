using BankApi.Application.Common.Abstractions;
using BankApi.Application.Customers;

namespace BankApi.Application.Reports;

public class ReportService(IReportQueries queries) : IReportService
{
    public Task<AccountStatementResponse> GetStatementAsync(
        Guid accountId, StatementQuery query, CancellationToken cancellationToken) =>
        queries.GetStatementAsync(accountId, query, cancellationToken);

    public Task<IReadOnlyList<MonthlySummaryResponse>> GetMonthlySummaryAsync(
        Guid accountId, int year, CancellationToken cancellationToken) =>
        queries.GetMonthlySummaryAsync(accountId, year, cancellationToken);

    public Task<IReadOnlyList<TopCustomerResponse>> GetTopCustomersAsync(
        CancellationToken cancellationToken) =>
        queries.GetTopCustomersAsync(cancellationToken);

    public Task<PagedResponse<TransactionSearchLineResponse>> SearchTransactionsAsync(
        TransactionSearchQuery query, CancellationToken cancellationToken) =>
        queries.SearchTransactionsAsync(query, cancellationToken);
}