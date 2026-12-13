using BankApi.Application.Common.Abstractions;
using BankApi.Application.Common.Exceptions;
using BankApi.Application.Reports;
using MediatR;

namespace BankApi.Application.Accounts.Queries.GetAccountStatement;

public sealed class GetAccountStatementHandler(
    IAccountRepository accounts,
    IAccountQueries queries) : IRequestHandler<GetAccountStatementQuery, AccountStatementResponse>
{
    public async Task<AccountStatementResponse> Handle(
        GetAccountStatementQuery query, CancellationToken cancellationToken)
    {
        if (!await accounts.ExistsAsync(query.AccountId, cancellationToken))
        {
            throw new NotFoundExceptions("Account", query.AccountId);
        }

        return await queries.GetStatementAsync(query.AccountId, query.Filter, cancellationToken);
    }
}