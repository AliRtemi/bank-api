using BankApi.Application.Common.Abstractions;
using BankApi.Application.Common.Exceptions;
using BankApi.Application.Reports;

namespace BankApi.Application.Accounts.Queries.GetAccountStatement;

public sealed class GetAccountStatementHandler(
    IAccountRepository accounts,
    IAccountQueries queries)
{
    public async Task<AccountStatementResponse> HandleAsync(
        GetAccountStatementQuery query, CancellationToken cancellationToken)
    {
        if (!await accounts.ExistsAsync(query.AccountId, cancellationToken))
        {
            throw new NotFoundExceptions("Account", query.AccountId);
        }

        return await queries.GetStatementAsync(query.AccountId, query.Filter, cancellationToken);
    }
}