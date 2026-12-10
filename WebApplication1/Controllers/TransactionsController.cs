using Microsoft.AspNetCore.Mvc;
using BankApi.Application.Transactions;

namespace WebApplication1.Controllers;

/// <summary>Deposit, withdraw, transfer money and view transaction history.</summary>
[ApiController]
[Produces("application/json")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
public sealed class TransactionsController(ITransactionService transactions) : ControllerBase
{
    /// <summary>Deposits money into an active account.</summary>
    /// <param name="id">Account id.</param>
    /// <param name="request">Deposit amount and optional reference.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Deposit succeeded.</response>
    /// <response code="400">Invalid amount.</response>
    /// <response code="404">Account not found.</response>
    /// <response code="409">Account is not active.</response>
    [HttpPost("api/accounts/{id:guid}/deposit")]
    [ProducesResponseType<TransactionResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TransactionResponse>> Deposit(Guid id, AmountRequest request, CancellationToken cancellationToken) =>
        await transactions.DepositAsync(id, request, cancellationToken);

    /// <summary>Withdraws money from an active account.</summary>
    /// <param name="id">Account id.</param>
    /// <param name="request">Withdrawal amount and optional reference.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Withdrawal succeeded.</response>
    /// <response code="400">Invalid amount.</response>
    /// <response code="404">Account not found.</response>
    /// <response code="409">Account is not active.</response>
    /// <response code="422">Insufficient funds.</response>
    [HttpPost("api/accounts/{id:guid}/withdraw")]
    [ProducesResponseType<TransactionResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<TransactionResponse>> Withdraw(Guid id, AmountRequest request, CancellationToken cancellationToken) =>
        await transactions.WithdrawAsync(id, request, cancellationToken);

    /// <summary>Transfers money between two active accounts.</summary>
    /// <param name="request">Source account, destination account, amount and reference.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Transfer succeeded (returns TransferOut and TransferIn).</response>
    /// <response code="400">Invalid transfer request.</response>
    /// <response code="404">Source or destination account not found.</response>
    /// <response code="409">One of the accounts is not active.</response>
    /// <response code="422">Insufficient funds or same-account transfer.</response>
    [HttpPost("api/transfers")]
    [ProducesResponseType<IReadOnlyList<TransactionResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<IReadOnlyList<TransactionResponse>>> Transfer(TransferRequest request, CancellationToken cancellationToken) =>
        Ok(await transactions.TransferAsync(request, cancellationToken));

    /// <summary>Lists transactions for an account, newest first.</summary>
    /// <param name="id">Account id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">List of transactions.</response>
    /// <response code="404">Account not found.</response>
    [HttpGet("api/accounts/{id:guid}/transactions")]
    [ProducesResponseType<IReadOnlyList<TransactionResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<TransactionResponse>>> GetByAccount(Guid id, CancellationToken cancellationToken) =>
        Ok(await transactions.GetByAccountAsync(id, cancellationToken));
}