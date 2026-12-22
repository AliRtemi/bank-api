using BankApi.Domain.Dtos;
using MediatR;

namespace BankApi.Domain.Commands;

public sealed record CreateCustomerCommand(
    string FullName, string Email, string PhoneNumber) : IRequest<CustomerDto>;

public sealed record UpdateCustomerCommand(
    Guid Id, string FullName, string Email, string PhoneNumber) : IRequest;

public sealed record DeleteCustomerCommand(Guid Id) : IRequest;