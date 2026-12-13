using BankApi.Application.Transactions;
using MediatR;

namespace BankApi.Application.Accounts.Commands.Withdraw;

public sealed record WithdrawCommand(Guid AccountId, decimal Amount, string? Reference) : IRequest<TransactionResponse>;