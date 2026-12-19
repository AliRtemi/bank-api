using BankApi.Application.Common.Abstractions;
using BankApi.Application.Common.Exceptions;
using BankApi.Application.Reports;
using MediatR;

namespace BankApi.Application.Accounts.Queries.GetAccountStatement;

public sealed class GetAccountStatementHandler(
    IAccountQueries queries,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : IRequestHandler<GetAccountStatementQuery, AccountStatementResponse>
{
    public async Task<AccountStatementResponse> Handle(
        GetAccountStatementQuery query, CancellationToken cancellationToken)
    {
        var account = await unitOfWork.Accounts.GetByIdAsync(query.AccountId, cancellationToken)
            ?? throw new NotFoundExceptions("Account", query.AccountId);

        if (!currentUser.IsAdmin && account.CustomerId != currentUser.CustomerId)
            throw new ForbiddenAccessException();

        return await queries.GetStatementAsync(query.AccountId, query.Filter, cancellationToken);
    }
}