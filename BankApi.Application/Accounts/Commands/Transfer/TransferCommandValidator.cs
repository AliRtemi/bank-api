using FluentValidation;

namespace BankApi.Application.Transfers.Commands.Transfer;

public sealed class TransferCommandValidator : AbstractValidator<TransferCommand>
{
    public TransferCommandValidator()
    {
        RuleFor(x => x.FromAccountId).NotEmpty();
        RuleFor(x => x.ToAccountId)
            .NotEmpty()
            .NotEqual(x => x.FromAccountId)
            .WithMessage("Destination account must be different from source account.");
        RuleFor(x => x.Amount)
            .GreaterThan(0)
            .PrecisionScale(18, 2, true)
            .WithMessage("Amount must have at most 2 decimal places.");
        RuleFor(x => x.Reference).MaximumLength(100);
    }
}