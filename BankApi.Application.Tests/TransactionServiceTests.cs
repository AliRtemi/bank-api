using BankApi.Application.Common.Abstractions;
using BankApi.Application.Transactions;
using BankApi.Domain.Entities;
using BankApi.Domain.Enums;
using BankApi.Domain.Exceptions;
using Microsoft.Extensions.Logging.Abstractions;

namespace BankApi.Application.Tests;

public class TransactionServiceTests
{
    [Fact]
    public async Task DepositAsync_ValidAmount_UpdatesBalanceAndSavesOnce()
    {
        var clock = new FakeClock(new DateTimeOffset(2025, 1, 1, 0, 0, 0, TimeSpan.Zero));
        var account = Account.Open(Guid.NewGuid(), "100000000001", AccountType.Checking, clock.UtcNow);
        var accounts = new FakeAccountRepository(account);
        var transactions = new FakeTransactionRepository();
        var uow = new FakeUnitOfWork();

        var service = new TransactionService(
            accounts, transactions, uow, clock, NullLogger<TransactionService>.Instance);

        var result = await service.DepositAsync(
            account.Id,
            new AmountRequest { Amount = 150m, Reference = "Test deposit" },
            CancellationToken.None);

        Assert.Equal(150m, account.Balance);
        Assert.Equal(150m, result.BalanceAfter);
        Assert.Single(transactions.Items);
        Assert.Equal(1, uow.SaveCalls);
    }

    [Fact]
    public async Task WithdrawAsync_InsufficientFunds_ThrowsDomainExceptionAndDoesNotSave()
    {
        var clock = new FakeClock(new DateTimeOffset(2025, 1, 1, 0, 0, 0, TimeSpan.Zero));
        var account = Account.Open(Guid.NewGuid(), "100000000001", AccountType.Checking, clock.UtcNow);
        account.Deposit(100m, "Initial", clock.UtcNow);

        var accounts = new FakeAccountRepository(account);
        var transactions = new FakeTransactionRepository();
        var uow = new FakeUnitOfWork();

        var service = new TransactionService(
            accounts, transactions, uow, clock, NullLogger<TransactionService>.Instance);

        await Assert.ThrowsAsync<DomainException>(() =>
            service.WithdrawAsync(
                account.Id,
                new AmountRequest { Amount = 150m, Reference = "Too much" },
                CancellationToken.None));

        Assert.Equal(100m, account.Balance);
        Assert.Empty(transactions.Items);
        Assert.Equal(0, uow.SaveCalls);
    }

    private sealed class FakeClock(DateTimeOffset now) : IClock
    {
        public DateTimeOffset UtcNow { get; } = now;
    }

    private sealed class FakeUnitOfWork : IUnitOfWork
    {
        public int SaveCalls { get; private set; }

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            SaveCalls++;
            return Task.FromResult(1);
        }
    }

    private sealed class FakeAccountRepository(params Account[] seed) : IAccountRepository
    {
        private readonly List<Account> _accounts = [.. seed];

        public Task<Account?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
            Task.FromResult(_accounts.FirstOrDefault(a => a.Id == id));

        public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken) =>
            Task.FromResult(_accounts.Any(a => a.Id == id));

        public Task<IReadOnlyList<Account>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<Account>>(_accounts.Where(a => a.CustomerId == customerId).ToList());

        public Task<bool> AccountNumberExistsAsync(string accountNumber, CancellationToken cancellationToken) =>
            Task.FromResult(_accounts.Any(a => a.AccountNumber == accountNumber));

        public void Add(Account account) => _accounts.Add(account);
    }

    private sealed class FakeTransactionRepository : ITransactionRepository
    {
        public List<Transaction> Items { get; } = [];

        public void Add(Transaction transaction) => Items.Add(transaction);

        public Task<IReadOnlyList<Transaction>> GetByAccountIdAsync(Guid accountId, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<Transaction>>(Items.Where(t => t.AccountId == accountId).ToList());
    }
}