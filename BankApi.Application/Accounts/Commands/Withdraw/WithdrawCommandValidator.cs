using FluentValidation;

namespace BankApi.Application.Accounts.Commands.Withdraw;

public sealed class WithdrawCommandValidator : AbstractValidator<WithdrawCommand>
{
    public WithdrawCommandValidator()
    {
        RuleFor(x => x.AccountId).NotEmpty();
        RuleFor(x => x.Amount)
            .GreaterThan(0)
            .PrecisionScale(18, 2, true)
            .WithMessage("Amount must have at most 2 decimal places.");
        RuleFor(x => x.Reference).MaximumLength(100);
    }
}