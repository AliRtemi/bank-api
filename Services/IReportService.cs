using WebApplication1.Classes;

namespace WebApplication1.Services;

public interface IReportService
{
    Task<AccountStatementResponse> GetStatementAsync(
        Guid accountId, StatementQuery query, CancellationToken cancellationToken);

    Task<IReadOnlyList<MonthlySummaryResponse>> GetMonthlySummaryAsync(
        Guid AccountId, int year,  CancellationToken cancellationToken);

    Task<IReadOnlyList<TopCustomerResponse>> GetTopCustomersAsync(
        CancellationToken cancellationToken);

    Task<PagedResponse<TransactionSearchLineResponse>> SearchTransactionsAsync(
        TransactionSearchQuery query,  CancellationToken cancellationToken);
}
