using BankApi.Application.Common.Abstractions;
using MediatR;

namespace BankApi.Application.Auth.Commands.Login;

public sealed record LoginCommand(string Email, string Password) : IRequest<AccessToken>;