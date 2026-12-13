namespace BankApi.Application.Common.Options;

public sealed class BankOptions
{
    public const string SectionName = "Bank";
    public decimal MinimumOpeningBalance { get; init; } = 50m;
}