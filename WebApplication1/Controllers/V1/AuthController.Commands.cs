using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace WebApplication1.Controllers.V1;

public partial class AuthController
{
    [HttpPost("register")]
    [SwaggerOperation(summary: "Register a new customer user")]
    public async Task<ApiResponse<RegisterDto>> RegisterAsync(RegisterCommand command)
        => await Mediator(command);

    [HttpPost("login")]
    [SwaggerOperation(summary: "Log in and receive a JWT access token")]
    public async Task<ApiResponse<AccessTokenDto>> LoginAsync(LoginCommand command)
        => await Mediator(command);
}