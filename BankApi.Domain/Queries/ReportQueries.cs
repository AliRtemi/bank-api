using BankApi.Domain.Dtos;
using MediatR;

namespace BankApi.Domain.Queries;

public sealed record GetMonthlySummaryQuery(Guid AccountId, int Year) : IRequest<IReadOnlyList<MonthlySummaryDto>>;
public sealed record GetTopCustomersQuery() : IRequest<IReadOnlyList<TopCustomerDto>>;
public sealed record SearchTransactionsQuery(TransactionSearchQuery Filter) : IRequest<PagedDto<TransactionSearchLineDto>>;