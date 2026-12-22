using BankApi.Application.Common.Abstractions;
using BankApi.Domain.Entities;
using BankApi.Domain.Enums;
using MediatR;

namespace BankApi.Application.Auth.Commands.Register;

public sealed class RegisterHandler(
    IPasswordService passwords,
    IUnitOfWork unitOfWork,
    IClock clock) : IRequestHandler<RegisterCommand, RegisterDto>
{
    public async Task<RegisterDto> Handle(
        RegisterCommand cmd, CancellationToken cancellationToken)
    {
        var normalizedEmail = cmd.Email.Trim().ToLowerInvariant();
        if (await unitOfWork.Users.EmailExistsAsync(normalizedEmail, cancellationToken))
        {
            throw AppException.AlreadyExists("A user with this email already exists.");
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

        unitOfWork.Customers.Add(customer);
        unitOfWork.Users.Add(user);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return new RegisterDto(user.Id, customer.Id, user.Email);
    }
}