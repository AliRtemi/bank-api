using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers;

[ApiController]
[Authorize]
public abstract class BaseApiController(IMediator mediator) : ControllerBase
{
    protected async Task<ApiResponse> Mediator(IRequest request)
    {
        await mediator.Send(request, HttpContext.RequestAborted);
        return Ok();
    }

    protected async Task<ApiResponse<TResponse>> Mediator<TResponse>(IRequest<TResponse> request)
        => Ok(await mediator.Send(request, HttpContext.RequestAborted));
}