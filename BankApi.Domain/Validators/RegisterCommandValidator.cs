using BankApi.Domain.Commands;
using FluentValidation;

namespace BankApi.Domain.Validators;

public sealed class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Email)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .EmailAddress();

        RuleFor(x => x.PhoneNumber)
            .NotEmpty()
            .MaximumLength(30);

        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(8)
            .Matches("[A-Z]").WithMessage("Password must contain at least one upper-case letter.")
            .Matches("[a-z]").WithMessage("Password must contain at least one lower-case letter.")
            .Matches("[0-9]").WithMessage("Password must contain at least one digit.");
    }
}