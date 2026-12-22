using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers.V1;

[Route("api/bank/v1/[controller]")]
public abstract class ApiController(IMediator mediator)
    : BaseApiController(mediator)
{
}