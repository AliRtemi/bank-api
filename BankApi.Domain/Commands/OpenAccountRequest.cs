using System.ComponentModel.DataAnnotations;
using BankApi.Domain.Enums;

namespace BankApi.Domain.Commands;

public sealed record OpenAccountRequest(
[Required] AccountType? Type,
[Range(typeof(decimal), "0", "1000000000")] decimal OpeningDeposit);
