using BankApi.Application.Auth.Commands.Register;
using BankApi.Application.Common.Options;
using BankApi.Domain.Enums;
using BankApi.Domain.Validators;
using FluentValidation;
using FluentValidation.TestHelper;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using WebApplication1.Validators;

namespace BankApi.Application.Tests;

public class ValidatorTests
{
    [Fact]
    public void Deposit_ValidCommand_Passes()
    {
        var validator = new DepositCommandValidator();
        var result = validator.TestValidate(new DepositCommand(Guid.NewGuid(), 10.50m, "Salary"));
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Deposit_ThreeDecimals_FailsOnAmount()
    {
        var validator = new DepositCommandValidator();
        var result = validator.TestValidate(new DepositCommand(Guid.NewGuid(), 10.555m, null));
        result.ShouldHaveValidationErrorFor(x => x.Amount);
    }

    [Fact]
    public void Withdraw_ValidCommand_Passes()
    {
        var validator = new WithdrawCommandValidator();
        var result = validator.TestValidate(new WithdrawCommand(Guid.NewGuid(), 25.00m, "ATM"));
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Withdraw_ZeroAmount_FailsOnAmount()
    {
        var validator = new WithdrawCommandValidator();
        var result = validator.TestValidate(new WithdrawCommand(Guid.NewGuid(), 0m, null));
        result.ShouldHaveValidationErrorFor(x => x.Amount);
    }

    [Fact]
    public void Transfer_ValidCommand_Passes()
    {
        var validator = new TransferCommandValidator();
        var result = validator.TestValidate(
            new TransferCommand(Guid.NewGuid(), Guid.NewGuid(), 50.00m, "Rent"));
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Transfer_SameAccount_FailsOnToAccountId()
    {
        var id = Guid.NewGuid();
        var validator = new TransferCommandValidator();
        var result = validator.TestValidate(new TransferCommand(id, id, 50.00m, null));
        result.ShouldHaveValidationErrorFor(x => x.ToAccountId);
    }

    [Fact]
    public void OpenAccount_ValidCommand_Passes()
    {
        var opts = Options.Create(new BankOptions { MinimumOpeningBalance = 50m });
        var validator = new OpenAccountCommandValidator(opts);
        var result = validator.TestValidate(
            new OpenAccountCommand(Guid.NewGuid(), AccountType.Savings, 100.00m));
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void OpenAccount_BelowMinimum_FailsOnOpeningDeposit()
    {
        var opts = Options.Create(new BankOptions { MinimumOpeningBalance = 50m });
        var validator = new OpenAccountCommandValidator(opts);
        var result = validator.TestValidate(
            new OpenAccountCommand(Guid.NewGuid(), AccountType.Savings, 10.00m));
        result.ShouldHaveValidationErrorFor(x => x.OpeningDeposit);
    }

    [Fact]
    public void Register_ValidCommand_Passes()
    {
        var validator = new RegisterCommandValidator();
        var result = validator.TestValidate(
            new RegisterCommand("Salma Ali", "salma@example.com", "0912345678", "Pass1234"));
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Register_InvalidEmailAndWeakPassword_FailsOnBoth()
    {
        var validator = new RegisterCommandValidator();
        var result = validator.TestValidate(
            new RegisterCommand("Salma Ali", "not-an-email", "0912345678", "short"));
        result.ShouldHaveValidationErrorFor(x => x.Email);
        result.ShouldHaveValidationErrorFor(x => x.Password);
    }

    [Fact]
    public void Every_command_validator_is_registered()
    {
        var services = new ServiceCollection();
        services.AddOptions<BankOptions>();
        services.AddValidatorsFromAssembly(
            typeof(DepositCommandValidator).Assembly);
        var provider = services.BuildServiceProvider();

        Assert.NotNull(provider.GetService<IValidator<RegisterCommand>>());
        Assert.NotNull(provider.GetService<IValidator<DepositCommand>>());
        Assert.NotNull(provider.GetService<IValidator<WithdrawCommand>>());
        Assert.NotNull(provider.GetService<IValidator<TransferCommand>>());
        Assert.NotNull(provider.GetService<IValidator<OpenAccountCommand>>());
    }
}