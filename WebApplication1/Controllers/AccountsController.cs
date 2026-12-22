using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class AccountsController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<AccountDto>> Open(
        [FromBody] OpenAccountCommand command, CancellationToken cancellationToken)
        => Ok(await mediator.Send(command, cancellationToken));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<AccountDto>> GetById(
        Guid id, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetAccountByIdQuery(id), cancellationToken));

    [HttpGet("customer/{customerId:guid}")]
    public async Task<ActionResult<IReadOnlyList<AccountDto>>> GetByCustomer(
        Guid customerId, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetCustomerAccountsQuery(customerId), cancellationToken));
}