using BankApi.Application.Common.Absteraction;
using BankApi.Application.Common.Abstractions;
using BankApi.Application.Common.Exceptions;
using BankApi.Domain.Entities;
using BankApi.Domain.Enums;
using MediatR;

namespace BankApi.Application.Auth.Commands.Register;

public sealed class RegisterHandler(
    IUserRepository users,
    ICustomerRepository customers,
    IPasswordService passwords,
    IUnitOfWork unitOfWork,
    IClock clock) : IRequestHandler<RegisterCommand, RegisterResponse>
{
    public async Task<RegisterResponse> Handle(
        RegisterCommand cmd, CancellationToken cancellationToken)
    {
        var normalizedEmail = cmd.Email.Trim().ToLowerInvariant();
        if (await users.EmailExistsAsync(normalizedEmail, cancellationToken))
        {
            throw new BusinessRuleException("A user with this email already exists.", 409);
        }

        var customer = new Customer
        {
            Id = Guid.NewGuid(),
            FullName = cmd.FullName.Trim(),
            Email = normalizedEmail,
            PhoneNumber = cmd.PhoneNumber.Trim(),
            AccountBalance = 0,
            CreatedAt = clock.UtcNow
        };

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = normalizedEmail,
            Role = UserRole.Customer,
            CustomerId = customer.Id
        };
        user.PasswordHash = passwords.Hash(user, cmd.Password);

        customers.Add(customer);
        users.Add(user);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return new RegisterResponse(user.Id, customer.Id, user.Email);
    }
}