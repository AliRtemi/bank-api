using BankApi.Application.Accounts.Commands.Deposit;
using BankApi.Application.Accounts.Commands.Withdraw;
using BankApi.Application.Accounts.Queries.GetAccountTransactions;
using BankApi.Application.Transactions;
using BankApi.Application.Transfers.Commands.Transfer;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers;

/// <summary>Deposit, withdraw, transfer money and view transaction history.</summary>
[ApiController]
[Produces("application/json")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
[Authorize]
public sealed class TransactionsController(ISender sender) : ControllerBase
{
    /// <summary>Deposits money into an active or frozen account.</summary>
    /// <param name="id">Account id.</param>
    /// <param name="request">Deposit amount and optional reference.</param>
    /// <param name="handler">Deposit handler.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Deposit succeeded.</response>
    /// <response code="400">Invalid amount.</response>
    /// <response code="404">Account not found.</response>
    /// <response code="409">Concurrency conflict.</response>
    /// <response code="422">Account is closed or rule violated.</response>
    [HttpPost("api/accounts/{id:guid}/deposit")]
    [ProducesResponseType<TransactionResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<TransactionResponse>> Deposit(
        Guid id,
        AmountRequest request,
        [FromServices] DepositHandler handler,
        CancellationToken cancellationToken) =>
        await sender.Send(new DepositCommand(id, request.Amount, request.Reference), cancellationToken);

    /// <summary>Withdraws money from an active account.</summary>
    /// <param name="id">Account id.</param>
    /// <param name="request">Withdrawal amount and optional reference.</param>
    /// <param name="handler">Withdraw handler.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Withdrawal succeeded.</response>
    /// <response code="400">Invalid amount.</response>
    /// <response code="404">Account not found.</response>
    /// <response code="409">Concurrency conflict.</response>
    /// <response code="422">Insufficient funds or account not active.</response>
    [HttpPost("api/accounts/{id:guid}/withdraw")]
    [ProducesResponseType<TransactionResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<TransactionResponse>> Withdraw(
        Guid id,
        AmountRequest request,
        [FromServices] WithdrawHandler handler,
        CancellationToken cancellationToken) =>
        await sender.Send(new WithdrawCommand(id, request.Amount, request.Reference), cancellationToken);

    /// <summary>Transfers money between two accounts.</summary>
    /// <param name="request">Source account, destination account, amount and reference.</param>
    /// <param name="handler">Transfer handler.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Transfer succeeded (returns TransferOut and TransferIn).</response>
    /// <response code="400">Invalid transfer request.</response>
    /// <response code="404">Source or destination account not found.</response>
    /// <response code="409">Concurrency conflict.</response>
    /// <response code="422">Insufficient funds, same-account transfer, or invalid status.</response>
    [HttpPost("api/transfers")]
    [ProducesResponseType<IReadOnlyList<TransactionResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<IReadOnlyList<TransactionResponse>>> Transfer(
        TransferRequest request,
        [FromServices] TransferHandler handler,
        CancellationToken cancellationToken) =>
        Ok(await sender.Send(
            new TransferCommand(request.FromAccountId!.Value, request.ToAccountId!.Value, request.Amount, request.Reference),
            cancellationToken));

    /// <summary>Lists transactions for an account, newest first.</summary>
    /// <param name="id">Account id.</param>
    /// <param name="handler">Get account transactions handler.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">List of transactions.</response>
    /// <response code="404">Account not found.</response>
    [HttpGet("api/accounts/{id:guid}/transactions")]
    [ProducesResponseType<IReadOnlyList<TransactionResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<TransactionResponse>>> GetByAccount(
        Guid id,
        [FromServices] GetAccountTransactionsHandler handler,
        CancellationToken cancellationToken) =>
        Ok(await sender.Send(new GetAccountTransactionsQuery(id), cancellationToken));
}