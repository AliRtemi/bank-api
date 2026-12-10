using Microsoft.AspNetCore.Mvc;
using BankApi.Application.Accounts;

namespace WebApplication1.Controllers;

/// <summary>Open and inspect customer bank accounts.</summary>
[ApiController]
[Produces("application/json")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
public sealed class AccountsController(IAccountService accounts) : ControllerBase
{
    /// <summary>Opens a new account for an existing customer.</summary>
    /// <param name="customerId">Id of the customer who will own the account.</param>
    /// <param name="request">Account type and opening deposit.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="201">The account was opened.</response>
    /// <response code="400">Invalid input.</response>
    /// <response code="404">The customer does not exist.</response>
    [HttpPost("api/customers/{customerId:guid}/accounts")]
    [ProducesResponseType<AccountResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AccountResponse>> Open(Guid customerId, OpenAccountRequest request, CancellationToken cancellationToken)
    {
        var response = await accounts.OpenAsync(customerId, request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    /// <summary>Lists all accounts belonging to a customer.</summary>
    /// <param name="customerId">Customer id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">List of accounts (empty if none).</response>
    /// <response code="404">The customer does not exist.</response>
    [HttpGet("api/customers/{customerId:guid}/accounts")]
    [ProducesResponseType<IReadOnlyList<AccountResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<AccountResponse>>> GetForCustomer(Guid customerId, CancellationToken cancellationToken)
    {
        return Ok(await accounts.GetByCustomerAsync(customerId, cancellationToken));
    }

    /// <summary>Gets a single account by id.</summary>
    /// <param name="id">Account id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">The account was found.</response>
    /// <response code="404">The account does not exist.</response>
    [HttpGet("api/accounts/{id:guid}")]
    [ProducesResponseType<AccountResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AccountResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        return await accounts.GetByIdAsync(id, cancellationToken);
    }
}