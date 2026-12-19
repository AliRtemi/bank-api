using BankApi.Domain.Dtos;
using BankApi.Domain.Enums;
using BankApi.Domain.Dtos.Auth;
using MediatR;

namespace BankApi.Domain.Commands;

public sealed record LoginCommand(string Email, string Password) : IRequest<AccessTokenDto>;