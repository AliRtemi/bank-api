using BankApi.Application.Customers;

namespace BankApi.Application.Reports;

public interface IReportService
{
    Task<AccountStatementDto> GetStatementAsync(
        Guid accountId, StatementQuery query, CancellationToken cancellationToken);

    Task<IReadOnlyList<MonthlySummaryDto>> GetMonthlySummaryAsync(
        Guid AccountId, int year,  CancellationToken cancellationToken);

    Task<IReadOnlyList<TopCustomerDto>> GetTopCustomersAsync(
        CancellationToken cancellationToken);

    Task<PagedDto<TransactionSearchLineDto>> SearchTransactionsAsync(
        TransactionSearchQuery query,  CancellationToken cancellationToken);
}
