namespace BankApi.Application.Transactions;

public interface ITransactionService
{
    Task<TransactionResponse> DepositAsync(Guid accountId, AmountRequest request, CancellationToken cancellationToken);
    Task<TransactionResponse> WithdrawAsync(Guid accountId, AmountRequest request, CancellationToken cancellationToken);
    Task<IReadOnlyList<TransactionResponse>> TransferAsync(TransferRequest request, CancellationToken cancellationToken);
    Task<IReadOnlyList<TransactionResponse>> GetByAccountAsync(Guid accountId, CancellationToken cancellationToken);
}
