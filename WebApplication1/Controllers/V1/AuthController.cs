using MediatR;
using Microsoft.AspNetCore.Authorization;

namespace WebApplication1.Controllers.V1;

[AllowAnonymous]
public partial class AuthController(IMediator mediator) : ApiController(mediator)
{
}