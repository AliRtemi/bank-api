using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class TransactionsController(IMediator mediator) : ControllerBase
{
    [HttpPost("deposit")]
    public async Task<ActionResult<TransactionDto>> Deposit(
        [FromBody] DepositCommand command, CancellationToken cancellationToken)
        => Ok(await mediator.Send(command, cancellationToken));

    [HttpPost("withdraw")]
    public async Task<ActionResult<TransactionDto>> Withdraw(
        [FromBody] WithdrawCommand command, CancellationToken cancellationToken)
        => Ok(await mediator.Send(command, cancellationToken));

    [HttpPost("transfer")]
    public async Task<ActionResult<IReadOnlyList<TransactionDto>>> Transfer(
        [FromBody] TransferCommand command, CancellationToken cancellationToken)
        => Ok(await mediator.Send(command, cancellationToken));

    [HttpGet("account/{accountId:guid}")]
    public async Task<ActionResult<IReadOnlyList<TransactionDto>>> GetByAccount(
        Guid accountId, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetAccountTransactionsQuery(accountId), cancellationToken));
}