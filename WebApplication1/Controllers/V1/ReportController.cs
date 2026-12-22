using MediatR;

namespace WebApplication1.Controllers.V1;

public partial class ReportController(IMediator mediator) : ApiController(mediator)
{
}