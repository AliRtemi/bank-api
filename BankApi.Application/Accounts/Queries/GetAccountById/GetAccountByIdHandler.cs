using BankApi.Application.Common.Abstractions;
using BankApi.Application.Common.Exceptions;
using MediatR;

namespace BankApi.Application.Accounts.Queries.GetAccountById;

public sealed class GetAccountByIdHandler(IUnitOfWork unitOfWork, ICurrentUser currentUser) : IRequestHandler<GetAccountByIdQuery, AccountDto>
{
    public async Task<AccountDto> Handle(
    GetAccountByIdQuery query, CancellationToken cancellationToken)
    {
        var account = await unitOfWork.Accounts.GetDtoByIdAsync(query.AccountId, cancellationToken)
            ?? throw new NotFoundExceptions("Account", query.AccountId);

        if (!currentUser.IsAdmin && account.CustomerId != currentUser.CustomerId)
            throw new ForbiddenAccessException();

        return account;
    }
}