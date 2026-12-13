using System.ComponentModel.DataAnnotations;
using BankApi.Domain.Entities;
using BankApi.Domain.Enums;

namespace BankApi.Application.Accounts;

public sealed record OpenAccountRequest(
    [Required] AccountType? Type,
    [Range(typeof(decimal), "0", "1000000000")] decimal OpeningDeposit);

public sealed record AccountResponse(
    Guid Id,
    string AccountNumber,
    Guid CustomerId,
    AccountType Type,
    decimal Balance,
    AccountStatus Status,
    DateTimeOffset OpenedAt);

public static class AccountMappings
{
    public static AccountResponse ToResponse(this Account a) =>
        new(a.Id, a.AccountNumber, a.CustomerId, a.Type, a.Balance, a.Status, a.OpenedAt);
}