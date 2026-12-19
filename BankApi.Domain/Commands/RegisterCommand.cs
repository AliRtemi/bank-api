using MediatR;
using BankApi.Domain.Dtos;

namespace BankApi.Domain.Commands;

public sealed record RegisterCommand(
    string FullName,
    string Email,
    string PhoneNumber,
    string Password) : IRequest<RegisterResponse>;