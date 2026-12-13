using BankApi.Application.Common.Absteraction;
using BankApi.Application.Common.Abstractions;
using BankApi.Application.Common.Exceptions;
using BankApi.Domain.Entities;
using BankApi.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;


namespace BankApi.Application.Transactions;

public class TransactionService(
    IBankDbContext db,
    IClock clock,
    ILogger<TransactionService> logger) : ITransactionService
{
    public async Task<TransactionResponse> DepositAsync(
        Guid accountId, AmountRequest request, CancellationToken cancellationToken)
    {
        var account = await db.Accounts
            .FirstOrDefaultAsync(a => a.Id == accountId, cancellationToken)
            ?? throw new NotFoundExceptions("Account", accountId);

        var tx = account.Deposit(request.Amount, request.Reference, clock.UtcNow);
        db.Transactions.Add(tx);

        try
        {
        await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            logger.LogWarning(ex, "Concurrency conflict on account {AccountId}", accountId);
            throw new BusinessRuleException(
                "The account was changed by another request. Please try again.",
                409);
        }

        logger.LogInformation("Deposited {Amount} to account {AccountId}", request.Amount, accountId);
        return tx.ToResponse();
    }

    public async Task<TransactionResponse> WithdrawAsync(
        Guid accountId, AmountRequest request, CancellationToken cancellationToken)
    {
        var account = await db.Accounts
            .FirstOrDefaultAsync(a => a.Id == accountId, cancellationToken)
            ?? throw new NotFoundExceptions("Account", accountId);

        var tx = account.Withdraw(request.Amount, request.Reference, clock.UtcNow);
        db.Transactions.Add(tx);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            logger.LogWarning(ex, "Concurrency conflict on account {AccountId}", accountId);
            throw new BusinessRuleException(
                "The account was changed by another request. Please try again.",
                409);
        }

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

        await using var dbTx = await db.Database.BeginTransactionAsync(cancellationToken);

        var from = await db.Accounts
            .FirstOrDefaultAsync(a => a.Id == fromId, cancellationToken)
            ?? throw new NotFoundExceptions("Account", fromId);

        var to = await db.Accounts
            .FirstOrDefaultAsync(a => a.Id == toId, cancellationToken)
            ?? throw new NotFoundExceptions("Account", toId);

        var now = clock.UtcNow;
        var reference = string.IsNullOrWhiteSpace(request.Reference)
            ? $"TRF-{Guid.NewGuid().ToString("N")[..8]}"
            : request.Reference;

        var outTx = from.TransferOut(request.Amount, reference, now);
        var inTx = to.TransferIn(request.Amount, reference, now);
        db.Transactions.AddRange(outTx, inTx);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            await dbTx.CommitAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            logger.LogWarning(ex, "Concurrency conflict on transfer {Reference}", reference);
            throw new BusinessRuleException(
                "The account was changed by another request. Please try again.",
                409);
        }

        logger.LogInformation(
            "Transferred {Amount} from {FromAccountId} to {ToAccountId} with reference {Reference}",
            request.Amount, fromId, toId, reference);

        return [outTx.ToResponse(), inTx.ToResponse()];
    }

    public async Task<IReadOnlyList<TransactionResponse>> GetByAccountAsync(
        Guid accountId, CancellationToken cancellationToken)
    {
        if (!await db.Accounts.AnyAsync(a => a.Id == accountId, cancellationToken))
        {
            throw new NotFoundExceptions("Account", accountId);
        }

        return await db.Transactions
            .Where(t => t.AccountId == accountId)
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new TransactionResponse(
                t.Id, t.AccountId, t.Type, t.Amount, t.BalanceAfter, t.Reference, t.CreatedAt))
            .ToListAsync(cancellationToken);
    }
}