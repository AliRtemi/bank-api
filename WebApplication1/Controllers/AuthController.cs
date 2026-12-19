using BankApi.Application.Auth;
using BankApi.Application.Auth.Commands.Login;
using BankApi.Application.Auth.Commands.Register;
using BankApi.Application.Common.Abstractions;
using BankApi.Domain.Commands;
using BankApi.Domain.Dtos;
using BankApi.Domain.Dtos.Auth;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers;

/// <summary>Register new customer accounts and log in to receive a JWT access token.</summary>
[ApiController]
[Route("api/auth")]
[AllowAnonymous]
[Produces("application/json")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
public sealed class AuthController(ISender sender) : ControllerBase
{
    /// <summary>Registers a new Customer user and creates their Customer record.</summary>
    /// <param name="request">Registration details.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="201">User registered. Call POST /api/auth/login next.</response>
    /// <response code="400">Invalid registration details.</response>
    /// <response code="409">Email is already registered.</response>
    [HttpPost("register")]
    [ProducesResponseType<RegisterResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RegisterResponse>> Register(
        RegisterRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new RegisterCommand(request.FullName, request.Email, request.PhoneNumber, request.Password),
            cancellationToken);

        return StatusCode(StatusCodes.Status201Created, result);
    }

    /// <summary>Logs in with email and password and returns a signed JWT access token.</summary>
    /// <param name="request">Login credentials.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <response code="200">Login succeeded.</response>
    /// <response code="401">Invalid email or password.</response>
    [HttpPost("login")]
    [ProducesResponseType<AccessTokenDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AccessTokenDto>> Login(
        LoginRequest request, CancellationToken cancellationToken) =>
        Ok(await sender.Send(new LoginCommand(request.Email, request.Password), cancellationToken));
}