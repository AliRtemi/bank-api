using MediatR;
using BankApi.Domain.Dtos;

namespace BankApi.Domain.Queries;

public sealed record GetAccountByIdQuery(Guid AccountId) : IRequest<AccountResponse>;