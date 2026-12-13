using BankApi.Application.Transactions;
using MediatR;

namespace BankApi.Application.Accounts.Commands.Deposit;

public sealed record DepositCommand(Guid AccountId, decimal Amount, string? Reference) : IRequest<TransactionResponse>;