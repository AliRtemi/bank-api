using System.ComponentModel.DataAnnotations;
using BankApi.Application.Accounts.Queries.GetAccountStatement;
using BankApi.Application.Customers;
using BankApi.Application.Reports;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers;

/// <summary>Account statements, monthly summaries, top customers and transaction search.</summary>
[ApiController]
[Produces("application/json")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
[Authorize]
public sealed class ReportsController(IReportService reports, ISender sender) : ControllerBase
{
    /// <summary>Returns a paged account statement with opening balance, newest first.</summary>
    /// <param name="id">Account id.</param>
    /// <param name="query">Optional date range and paging parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <param name="handler">Get account statement handler.</param>
    /// <response code="200">The account statement.</response>
    /// <response code="400">Invalid paging parameters.</response>
    /// <response code="404">Account not found.</response>
    [HttpGet("api/accounts/{id:guid}/statement")]
    [ProducesResponseType<AccountStatementResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AccountStatementResponse>> GetStatement(
    Guid id,
    [FromQuery] StatementQuery query,
    [FromServices] GetAccountStatementHandler handler,
    CancellationToken cancellationToken) =>
    await sender.Send(new GetAccountStatementQuery(id, query), cancellationToken);

    /// <summary>Returns monthly totals (in, out, count) for an account in a given year.</summary>
    /// <param name="id">Account id.</param>
    /// <param name="year">Calendar year (for example 2025).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Monthly summary rows.</response>
    /// <response code="400">Invalid year.</response>
    /// <response code="404">Account not found.</response>
    [HttpGet("api/accounts/{id:guid}/monthly-summary")]
    [ProducesResponseType<IReadOnlyList<MonthlySummaryResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IReadOnlyList<MonthlySummaryResponse>>> GetMonthlySummary(
        Guid id,
        [FromQuery, Range(1900, 2100)] int year,
        CancellationToken cancellationToken) =>
        Ok(await reports.GetMonthlySummaryAsync(id, year, cancellationToken));

    /// <summary>Returns the top 5 customers by total balance across all their accounts.</summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Up to 5 customers ordered by total balance descending.</response>
    [HttpGet("api/reports/top-customers")]
    [ProducesResponseType<IReadOnlyList<TopCustomerResponse>>(StatusCodes.Status200OK)]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IReadOnlyList<TopCustomerResponse>>> GetTopCustomers(
        CancellationToken cancellationToken) =>
        Ok(await reports.GetTopCustomersAsync(cancellationToken));

    /// <summary>Searches transactions with optional filters and paging.</summary>
    /// <param name="query">Optional filters (account, types, amount range, date range, text) and paging.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">A page of matching transactions.</response>
    /// <response code="400">Invalid paging parameters.</response>
    [HttpGet("api/transactions/search")]
    [ProducesResponseType<PagedResponse<TransactionSearchLineResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<PagedResponse<TransactionSearchLineResponse>>> SearchTransactions(
        [FromQuery] TransactionSearchQuery query,
        CancellationToken cancellationToken) =>
        await reports.SearchTransactionsAsync(query, cancellationToken);
}