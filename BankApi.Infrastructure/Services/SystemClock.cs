using BankApi.Application.Common.Abstractions;

namespace BankApi.Infrastructure.Services;

public sealed class SystemClock : IClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}