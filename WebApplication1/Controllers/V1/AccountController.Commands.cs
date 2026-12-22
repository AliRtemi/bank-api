using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace WebApplication1.Controllers.V1;

public partial class AccountController
{
    [HttpPost]
    [SwaggerOperation(summary: "Open a new bank account")]
    public async Task<ApiResponse<AccountDto>> OpenAccountAsync(OpenAccountCommand command)
        => await Mediator(command);
}