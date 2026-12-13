using BankApi.Application.Common.Abstractions;
using BankApi.Application.Common.Exceptions;
using Microsoft.Extensions.Logging;

namespace BankApi.Application.Transactions;

public class TransactionService(
    IAccountRepository accounts,
    ITransactionRepository transactions,
    IUnitOfWork unitOfWork,
    IClock clock,
    ILogger<TransactionService> logger) : ITransactionService
{
    public async Task<TransactionResponse> DepositAsync(
        Guid accountId, AmountRequest request, CancellationToken cancellationToken)
    {
        var account = await accounts.GetByIdAsync(accountId, cancellationToken)
            ?? throw new NotFoundExceptions("Account", accountId);

        var tx = account.Deposit(request.Amount, request.Reference, clock.UtcNow);
        transactions.Add(tx);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Deposited {Amount} to account {AccountId}", request.Amount, accountId);
        return tx.ToResponse();
    }

    public async Task<TransactionResponse> WithdrawAsync(
        Guid accountId, AmountRequest request, CancellationToken cancellationToken)
    {
        var account = await accounts.GetByIdAsync(accountId, cancellationToken)
            ?? throw new NotFoundExceptions("Account", accountId);

        var tx = account.Withdraw(request.Amount, request.Reference, clock.UtcNow);
        transactions.Add(tx);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Withdrew {Amount} from account {AccountId}", request.Amount, accountId);
        return tx.ToResponse();
    }

    public async Task<IReadOnlyList<TransactionResponse>> TransferAsync(
        TransferRequest request, CancellationToken cancellationToken)
    {
        var fromId = request.FromAccountId!.Value;
        var toId = request.ToAccountId!.Value;

        if (fromId == toId)
        {
            throw new BusinessRuleException("Cannot transfer to the same account.");
        }

        var from = await accounts.GetByIdAsync(fromId, cancellationToken)
            ?? throw new NotFoundExceptions("Account", fromId);

        var to = await accounts.GetByIdAsync(toId, cancellationToken)
            ?? throw new NotFoundExceptions("Account", toId);

        var now = clock.UtcNow;
        var reference = string.IsNullOrWhiteSpace(request.Reference)
            ? $"TRF-{Guid.NewGuid().ToString("N")[..8]}"
            : request.Reference;

        var outTx = from.TransferOut(request.Amount, reference, now);
        var inTx = to.TransferIn(request.Amount, reference, now);

        transactions.Add(outTx);
        transactions.Add(inTx);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Transferred {Amount} from {FromAccountId} to {ToAccountId} with reference {Reference}",
            request.Amount, fromId, toId, reference);

        return [outTx.ToResponse(), inTx.ToResponse()];
    }

    public async Task<IReadOnlyList<TransactionResponse>> GetByAccountAsync(
        Guid accountId, CancellationToken cancellationToken)
    {
        if (!await accounts.ExistsAsync(accountId, cancellationToken))
        {
            throw new NotFoundExceptions("Account", accountId);
        }

        var list = await transactions.GetByAccountIdAsync(accountId, cancellationToken);
        return list.Select(t => t.ToResponse()).ToList();
    }
}