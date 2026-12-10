namespace BankApi.Application.Common.Abstractions;

public interface IClock
{
    DateTimeOffset UtcNow {  get; }
}
