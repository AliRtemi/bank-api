using MediatR;

namespace WebApplication1.Controllers.V1;

public partial class AccountController(IMediator mediator) : ApiController(mediator)
{
}