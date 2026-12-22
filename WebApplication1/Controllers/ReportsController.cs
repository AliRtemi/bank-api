using System.ComponentModel.DataAnnotations;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ReportsController(IMediator mediator) : ControllerBase
{
    [HttpGet("statement/{accountId:guid}")]
    public async Task<ActionResult<AccountStatementDto>> GetStatement(
        Guid accountId, [FromQuery] StatementQuery query, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetAccountStatementQuery(accountId, query), cancellationToken));

    [Authorize(Roles = "Admin")]
    [HttpGet("monthly-summary/{accountId:guid}")]
    public async Task<ActionResult<IReadOnlyList<MonthlySummaryDto>>> GetMonthlySummary(
        Guid accountId, [FromQuery, Range(1900, 2100)] int year, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetMonthlySummaryQuery(accountId, year), cancellationToken));

    [Authorize(Roles = "Admin")]
    [HttpGet("top-customers")]
    public async Task<ActionResult<IReadOnlyList<TopCustomerDto>>> GetTopCustomers(
        CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetTopCustomersQuery(), cancellationToken));

    [Authorize(Roles = "Admin")]
    [HttpGet("transactions/search")]
    public async Task<ActionResult<PagedDto<TransactionSearchLineDto>>> SearchTransactions(
        [FromQuery] TransactionSearchQuery query, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new SearchTransactionsQuery(query), cancellationToken));
}