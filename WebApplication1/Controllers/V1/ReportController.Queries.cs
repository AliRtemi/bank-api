using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace WebApplication1.Controllers.V1;

public partial class ReportController
{
    [HttpGet("statement/{accountId:guid}")]
    [SwaggerOperation(summary: "Get a paged account statement")]
    public async Task<ApiResponse<AccountStatementDto>> GetAccountStatementAsync(
        Guid accountId, [FromQuery] StatementQuery query)
        => await Mediator(new GetAccountStatementQuery(accountId, query));

    [Authorize(Roles = "Admin")]
    [HttpGet("monthly-summary/{accountId:guid}")]
    [SwaggerOperation(summary: "Get monthly totals for an account")]
    public async Task<ApiResponse<IReadOnlyList<MonthlySummaryDto>>> GetMonthlySummaryAsync(
        Guid accountId, [FromQuery, Range(1900, 2100)] int year)
        => await Mediator(new GetMonthlySummaryQuery(accountId, year));

    [Authorize(Roles = "Admin")]
    [HttpGet("top-customers")]
    [SwaggerOperation(summary: "Get the top 5 customers by balance")]
    public async Task<ApiResponse<IReadOnlyList<TopCustomerDto>>> GetTopCustomersAsync()
        => await Mediator(new GetTopCustomersQuery());

    [Authorize(Roles = "Admin")]
    [HttpGet("transactions/search")]
    [SwaggerOperation(summary: "Search transactions with optional filters")]
    public async Task<ApiResponse<PagedDto<TransactionSearchLineDto>>> SearchTransactionsAsync(
        [FromQuery] TransactionSearchQuery query)
        => await Mediator(new SearchTransactionsQuery(query));
}