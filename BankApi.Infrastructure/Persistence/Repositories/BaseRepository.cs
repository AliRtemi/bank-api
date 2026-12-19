using System.Security.Principal;
using BankApi.Application.Common.Abstractions;
using BankApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BankApi.Infrastructure.Persistence.Repositories;

internal abstract class BaseRepository<T>(BankDbContext db) : IBaseRepository<T>
    where T : class, IEntity
{
    protected BankDbContext Db => db;
    protected DbSet<T> DbSet => db.Set<T>();

    public Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        DbSet.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

    public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken) =>
        DbSet.AnyAsync(e => e.Id == id, cancellationToken);

    public void Add(T entity) => DbSet.Add(entity);

    public void Remove(T entity) => DbSet.Remove(entity);
}