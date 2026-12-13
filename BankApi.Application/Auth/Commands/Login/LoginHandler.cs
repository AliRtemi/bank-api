using BankApi.Application.Common.Abstractions;
using BankApi.Application.Common.Exceptions;
using MediatR;

namespace BankApi.Application.Auth.Commands.Login;

public sealed class LoginHandler(
    IUserRepository users,
    IPasswordService passwords,
    ITokenService tokens) : IRequestHandler<LoginCommand, AccessToken>
{
    public async Task<AccessToken> Handle(
        LoginCommand cmd, CancellationToken cancellationToken)
    {
        var normalizedEmail = cmd.Email.Trim().ToLowerInvariant();
        var user = await users.GetByEmailAsync(normalizedEmail, cancellationToken);

        if (user is null || !passwords.Verify(user, cmd.Password))
        {
            throw new UnauthorizedException("Invalid email or password.");
        }

        return tokens.CreateToken(user);
    }
}