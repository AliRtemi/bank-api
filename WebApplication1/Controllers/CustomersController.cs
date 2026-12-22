using System.ComponentModel.DataAnnotations;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers;

[Authorize(Roles = "Admin")]
[ApiController]
[Route("api/[controller]")]
public class CustomersController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedDto<CustomerDto>>> GetAll(
        [FromQuery] CustomerQuery query, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetCustomersQuery(query), cancellationToken));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CustomerDto>> GetById(
        Guid id, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new GetCustomerByIdQuery(id), cancellationToken));

    [HttpGet("search")]
    public async Task<ActionResult<IReadOnlyList<CustomerDto>>> Search(
        [FromQuery, Required] string emailDomain, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new SearchCustomersByEmailDomainQuery(emailDomain), cancellationToken));

    [HttpPost]
    public async Task<ActionResult<CustomerDto>> Create(
        [FromBody] CreateCustomerCommand command, CancellationToken cancellationToken)
        => Ok(await mediator.Send(command, cancellationToken));

    [HttpPut]
    public async Task<IActionResult> Update(
        [FromBody] UpdateCustomerCommand command, CancellationToken cancellationToken)
    {
        await mediator.Send(command, cancellationToken);
        return Ok();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(
        Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteCustomerCommand(id), cancellationToken);
        return Ok();
    }
}