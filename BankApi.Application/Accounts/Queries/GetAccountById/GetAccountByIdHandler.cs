using BankApi.Application.Common.Abstractions;
using BankApi.Application.Common.Exceptions;
using MediatR;

namespace BankApi.Application.Accounts.Queries.GetAccountById;

public sealed class GetAccountByIdHandler(IAccountQueries queries, ICurrentUser currentUser) : IRequestHandler<GetAccountByIdQuery, AccountResponse>
{
    public async Task<AccountResponse> Handle(
    GetAccountByIdQuery query, CancellationToken cancellationToken)
    {
        var account = await queries.GetByIdAsync(query.AccountId, cancellationToken)
            ?? throw new NotFoundExceptions("Account", query.AccountId);

        if (!currentUser.IsAdmin && account.CustomerId != currentUser.CustomerId)
            throw new ForbiddenAccessException();

        return account;
    }
}