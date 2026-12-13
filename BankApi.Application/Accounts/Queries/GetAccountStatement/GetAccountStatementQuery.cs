using BankApi.Application.Reports;

namespace BankApi.Application.Accounts.Queries.GetAccountStatement;

public sealed record GetAccountStatementQuery(Guid AccountId, StatementQuery Filter);