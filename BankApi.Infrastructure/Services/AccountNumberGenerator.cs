using BankApi.Application.Common.Abstractions;

namespace BankApi.Infrastructure.Services;

public sealed class AccountNumberGenerator : IAccountNumberGenerator
{
    public string Generate() =>
        Random.Shared.NextInt64(100_000_000_000, 999_999_999_999).ToString();
}