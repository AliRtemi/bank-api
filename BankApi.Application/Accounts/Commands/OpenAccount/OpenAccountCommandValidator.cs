using BankApi.Application.Common.Options;
using FluentValidation;
using Microsoft.Extensions.Options;

namespace BankApi.Application.Accounts.Commands.OpenAccount;

public sealed class OpenAccountCommandValidator : AbstractValidator<OpenAccountCommand>
{
    public OpenAccountCommandValidator(IOptions<BankOptions> options)
    {
        var minimum = options.Value.MinimumOpeningBalance;

        RuleFor(x => x.CustomerId).NotEmpty();
        RuleFor(x => x.Type).IsInEnum();
        RuleFor(x => x.OpeningDeposit)
            .GreaterThanOrEqualTo(minimum)
            .WithMessage($"Opening deposit must be at least {minimum}.")
            .PrecisionScale(18, 2, true)
            .WithMessage("Opening deposit must have at most 2 decimal places.");
    }
}