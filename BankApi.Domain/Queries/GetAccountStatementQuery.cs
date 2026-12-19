using BankApi.Domain.Dtos;
using MediatR;

namespace BankApi.Domain.Queries;

public sealed record GetAccountStatementQuery(Guid AccountId, StatementQuery Filter) : IRequest<AccountStatementResponse>;