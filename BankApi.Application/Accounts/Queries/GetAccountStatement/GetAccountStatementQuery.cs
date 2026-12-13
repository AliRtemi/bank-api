using BankApi.Application.Reports;
using MediatR;

namespace BankApi.Application.Accounts.Queries.GetAccountStatement;

public sealed record GetAccountStatementQuery(Guid AccountId, StatementQuery Filter) : IRequest<AccountStatementResponse>;