using MediatR;

namespace BankApi.Application.Auth.Commands.Register;

public sealed record RegisterCommand(
    string FullName,
    string Email,
    string PhoneNumber,
    string Password) : IRequest<RegisterResponse>;