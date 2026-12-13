using BankApi.Application.Common.Exceptions;
using MediatR;

namespace BankApi.Application.Accounts.Queries.GetAccountById;

public sealed class GetAccountByIdHandler(IAccountQueries queries) : IRequestHandler<GetAccountByIdQuery, AccountResponse>
{
    public async Task<AccountResponse> Handle(
        GetAccountByIdQuery query, CancellationToken cancellationToken) =>
        await queries.GetByIdAsync(query.AccountId, cancellationToken)
        ?? throw new NotFoundExceptions("Account", query.AccountId);
}