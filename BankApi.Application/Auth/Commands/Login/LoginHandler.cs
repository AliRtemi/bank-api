using BankApi.Application.Common.Abstractions;
using BankApi.Application.Common.Exceptions;
using MediatR;

namespace BankApi.Application.Auth.Commands.Login;

public sealed class LoginHandler(
    IUnitOfWork unitOfWork,
    IPasswordService passwords,
    ITokenService tokens) : IRequestHandler<LoginCommand, AccessTokenDto>
{
    public async Task<AccessTokenDto> Handle(
        LoginCommand cmd, CancellationToken cancellationToken)
    {
        var normalizedEmail = cmd.Email.Trim().ToLowerInvariant();
        var user = await unitOfWork.Users.GetByEmailAsync(normalizedEmail, cancellationToken);

        if (user is null || !passwords.Verify(user, cmd.Password))
        {
            throw new UnauthorizedException("Invalid email or password.");
        }

        return tokens.CreateToken(user);
    }
}