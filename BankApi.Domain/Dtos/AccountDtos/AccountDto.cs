using System.ComponentModel.DataAnnotations;
using BankApi.Domain.Entities;
using BankApi.Domain.Enums;

namespace BankApi.Domain.Dtos;

public sealed record AccountDto(
    Guid Id,
    string AccountNumber,
    Guid CustomerId,
    AccountType Type,
    decimal Balance,
    AccountStatus Status,
    DateTimeOffset OpenedAt);

public static class AccountMappings
{
    public static AccountDto ToDto(this Account a) =>
        new(a.Id, a.AccountNumber, a.CustomerId, a.Type, a.Balance, a.Status, a.OpenedAt);
}