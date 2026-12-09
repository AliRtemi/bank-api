namespace WebApplication1.Classes;

public enum AccountType
{
    Checking,
    Savings
}

public enum AccountStatus
{
    Active,
    Frozen,
    Closed
}

public class Account
{
    public Guid Id { get; set; }
    public string AccountNumber {  get; set; } = string.Empty;
    public Guid CustomerId { get; set; }
    public AccountType Type { get; set; }
    public decimal Balance { get; set; }
    public AccountStatus Status { get; set; }
    public DateTimeOffset OpenedAt { get; set; }
    public Customer Customer { get; set; } = null!;
    public List<Transaction> Transactions { get; set; } = [];
    public uint Version { get; set; }
}
