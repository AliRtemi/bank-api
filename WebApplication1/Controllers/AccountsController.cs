using BankApi.Application.Accounts;
using BankApi.Application.Accounts.Commands.OpenAccount;
using BankApi.Application.Accounts.Queries.GetAccountById;
using BankApi.Application.Accounts.Queries.GetCustomerAccounts;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers;

/// <summary>Open and inspect customer bank accounts.</summary>
[ApiController]
[Produces("application/json")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
[Authorize]
public sealed class AccountsController(ISender sender) : ControllerBase
{
    /// <summary>Opens a new account for an existing customer.</summary>
    /// <param name="customerId">Id of the customer who will own the account.</param>
    /// <param name="request">Account type and opening deposit.</param>
    /// <param name="handler">Open account handler.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="201">The account was opened.</response>
    /// <response code="400">Invalid input.</response>
    /// <response code="404">The customer does not exist.</response>
    [HttpPost("api/customers/{customerId:guid}/accounts")]
    [ProducesResponseType<AccountResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AccountResponse>> Open(
        Guid customerId,
        OpenAccountRequest request,
        [FromServices] OpenAccountHandler handler,
        CancellationToken cancellationToken)
    {
        var command = new OpenAccountCommand(customerId, request.Type!.Value, request.OpeningDeposit);
        var response = await sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    /// <summary>Lists all accounts belonging to a customer.</summary>
    /// <param name="customerId">Customer id.</param>
    /// <param name="handler">Get customer accounts handler.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">List of accounts (empty if none).</response>
    /// <response code="404">The customer does not exist.</response>
    [HttpGet("api/customers/{customerId:guid}/accounts")]
    [ProducesResponseType<IReadOnlyList<AccountResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<AccountResponse>>> GetForCustomer(
        Guid customerId,
        [FromServices] GetCustomerAccountsHandler handler,
        CancellationToken cancellationToken) =>
        Ok(await sender.Send(new GetCustomerAccountsQuery(customerId), cancellationToken));

    /// <summary>Gets a single account by id.</summary>
    /// <param name="id">Account id.</param>
    /// <param name="handler">Get account handler.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">The account was found.</response>
    /// <response code="404">The account does not exist.</response>
    [HttpGet("api/accounts/{id:guid}")]
    [ProducesResponseType<AccountResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AccountResponse>> GetById(
        Guid id,
        [FromServices] GetAccountByIdHandler handler,
        CancellationToken cancellationToken) =>
        await sender.Send(new GetAccountByIdQuery(id), cancellationToken);
}