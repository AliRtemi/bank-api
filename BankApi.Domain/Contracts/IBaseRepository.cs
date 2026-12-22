using System.Security.Principal;
using BankApi.Domain.Entities;


namespace BankApi.Domain.Contracts;

public interface IBaseRepository<T> where T : class, IEntity
{
    Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken);
    void Add(T entity);
    void Remove(T entity);
}