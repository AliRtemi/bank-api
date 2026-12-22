using MediatR;

namespace WebApplication1.Controllers.V1;

public partial class TransactionController(IMediator mediator) : ApiController(mediator)
{
}