using MediatR;
using Microsoft.AspNetCore.Authorization;

namespace WebApplication1.Controllers.V1;

[Authorize(Roles = "Admin")]
public partial class CustomerController(IMediator mediator) : ApiController(mediator)
{
}