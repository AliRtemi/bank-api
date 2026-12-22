using BankApi.Domain.Enums;
using BankApi.Domain.Exceptions;

namespace BankApi.Domain.Entities;

public class Account : IEntity
{
    private Account() { } // used by EF Core

    public Guid Id { get; private set; }
    public string AccountNumber { get; private set; } = string.Empty;
    public Guid CustomerId { get; private set; }
    public AccountType Type { get; private set; }
    public decimal Balance { get; private set; }
    public AccountStatus Status { get; private set; }
    public DateTimeOffset OpenedAt { get; private set; }
    public uint Version { get; private set; } // xmin
    public Customer Customer { get; private set; } = null!;
    public List<Transaction> Transactions { get; private set; } = [];

    public static Account Open(
        Guid customerId,
        string accountNumber,
        AccountType type,
        DateTimeOffset now) => new()
        {
            Id = Guid.NewGuid(),
            CustomerId = customerId,
            AccountNumber = accountNumber,
            Type = type,
            Balance = 0m,
            Status = AccountStatus.Active,
            OpenedAt = now
        };

    public Transaction Deposit(decimal amount, string? reference, DateTimeOffset now)
    {
        EnsurePositive(amount);
        EnsureCanReceive();

        Balance += amount;
        return new Transaction(Id, TransactionType.Deposit, amount, Balance, reference, now);
    }

    public Transaction Withdraw(decimal amount, string? reference, DateTimeOffset now)
    {
        EnsurePositive(amount);
        EnsureCanPayOut(amount);

        Balance -= amount;
        return new Transaction(Id, TransactionType.Withdrawal, amount, Balance, reference, now);
    }

    public Transaction TransferOut(decimal amount, string? reference, DateTimeOffset now)
    {
        EnsurePositive(amount);
        EnsureCanPayOut(amount);

        Balance -= amount;
        return new Transaction(Id, TransactionType.TransferOut, amount, Balance, reference, now);
    }

    public Transaction TransferIn(decimal amount, string? reference, DateTimeOffset now)
    {
        EnsurePositive(amount);
        EnsureCanReceive();

        Balance += amount;
        return new Transaction(Id, TransactionType.TransferIn, amount, Balance, reference, now);
    }

    private static void EnsurePositive(decimal amount)
    {
        if (amount <= 0m)
            throw AppException.FailedPrecondition("Amount must be greater than zero.");
    }

    private void EnsureCanReceive()
    {
        if (Status == AccountStatus.Closed)
            throw AppException.FailedPrecondition($"Account {AccountNumber} is closed.");
    }

    private void EnsureCanPayOut(decimal amount)
    {
        if (Status != AccountStatus.Active)
            throw AppException.FailedPrecondition($"Account {AccountNumber} is not active.");
        if (Balance < amount)
            throw AppException.FailedPrecondition("Insufficient funds.");
    }
}