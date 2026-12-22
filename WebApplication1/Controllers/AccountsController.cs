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
    /// <param name="command">Account type and opening deposit.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="201">The account was opened.</response>
    /// <response code="400">Invalid input.</response>
    /// <response code="404">The customer does not exist.</response>
    [HttpPost("api/customers/{customerId:guid}/accounts")]
    [ProducesResponseType<AccountDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AccountDto>> Open(
        Guid customerId,
        OpenAccountCommand command,
        CancellationToken cancellationToken)
    {
        var response = await sender.Send(command with { CustomerId = customerId }, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    /// <summary>Lists all accounts belonging to a customer.</summary>
    /// <param name="customerId">Customer id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">List of accounts (empty if none).</response>
    /// <response code="404">The customer does not exist.</response>
    [HttpGet("api/customers/{customerId:guid}/accounts")]
    [ProducesResponseType<IReadOnlyList<AccountDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<AccountDto>>> GetForCustomer(
        Guid customerId,
        CancellationToken cancellationToken) =>
        Ok(await sender.Send(new GetCustomerAccountsQuery(customerId), cancellationToken));

    /// <summary>Gets a single account by id.</summary>
    /// <param name="id">Account id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">The account was found.</response>
    /// <response code="404">The account does not exist.</response>
    [HttpGet("api/accounts/{id:guid}")]
    [ProducesResponseType<AccountDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AccountDto>> GetById(
        Guid id,
        CancellationToken cancellationToken) =>
        await sender.Send(new GetAccountByIdQuery(id), cancellationToken);
}