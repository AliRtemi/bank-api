using BankApi.Application.Common.Abstractions;
using MediatR;

namespace BankApi.Application.Reports;

public sealed class GetMonthlySummaryHandler(IReportQueries queries)
    : IRequestHandler<GetMonthlySummaryQuery, IReadOnlyList<MonthlySummaryDto>>
{
    public Task<IReadOnlyList<MonthlySummaryDto>> Handle(
        GetMonthlySummaryQuery request, CancellationToken cancellationToken) =>
        queries.GetMonthlySummaryAsync(request.AccountId, request.Year, cancellationToken);
}

public sealed class GetTopCustomersHandler(IReportQueries queries)
    : IRequestHandler<GetTopCustomersQuery, IReadOnlyList<TopCustomerDto>>
{
    public Task<IReadOnlyList<TopCustomerDto>> Handle(
        GetTopCustomersQuery request, CancellationToken cancellationToken) =>
        queries.GetTopCustomersAsync(cancellationToken);
}

public sealed class SearchTransactionsHandler(IReportQueries queries)
    : IRequestHandler<SearchTransactionsQuery, PagedDto<TransactionSearchLineDto>>
{
    public Task<PagedDto<TransactionSearchLineDto>> Handle(
        SearchTransactionsQuery request, CancellationToken cancellationToken) =>
        queries.SearchTransactionsAsync(request.Filter, cancellationToken);
}