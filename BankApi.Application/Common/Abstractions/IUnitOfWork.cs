using BankApi.Application.Common.Absteraction;

namespace BankApi.Application.Common.Abstractions;

public interface IUnitOfWork
{
    ICustomerRepository Customers { get; }
    IAccountRepository Accounts { get; }
    ITransactionRepository Transactions { get; }
    IUserRepository Users { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}