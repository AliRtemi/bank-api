namespace WebApplication1.Classes;

public enum TransactionType
{
    Deposit,
    Withdrawal,
    TransferOut,
    TransferIn
}

public class Transaction
{
    public Guid Id {  get; set; }
    public Guid AccountId {  get; set; }
    public TransactionType Type { get; set; }
    public decimal Amount { get; set; }
    public decimal BalanceAfter { get; set; }
    public string? Reference { get; set;}
    public DateTimeOffset CreatedAt {  get; set; }
    public Account Account { get; set; } = null!;
}
