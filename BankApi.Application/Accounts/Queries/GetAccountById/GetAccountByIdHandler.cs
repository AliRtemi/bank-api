using BankApi.Application.Common.Exceptions;

namespace BankApi.Application.Accounts.Queries.GetAccountById;

public sealed class GetAccountByIdHandler(IAccountQueries queries)
{
    public async Task<AccountResponse> HandleAsync(
        GetAccountByIdQuery query, CancellationToken cancellationToken) =>
        await queries.GetByIdAsync(query.AccountId, cancellationToken)
        ?? throw new NotFoundExceptions("Account", query.AccountId);
}