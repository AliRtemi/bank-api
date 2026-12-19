using BankApi.Application.Common.Absteraction;
using BankApi.Application.Common.Abstractions;
using BankApi.Application.Customers;
using BankApi.Domain.Dtos;
using BankApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BankApi.Infrastructure.Persistence.Repositories;

internal sealed class CustomerRepository(BankDbContext Db) : BaseRepository<Customer>(Db), ICustomerRepository
{

    public Task<bool> HasAccountsAsync(Guid id, CancellationToken cancellationToken) =>
        Db.Accounts.AnyAsync(a => a.CustomerId == id, cancellationToken);

    public async Task<(IReadOnlyList<Customer> Items, int TotalCount)> GetPageAsync(
        CustomerQuery query, CancellationToken cancellationToken)
    {
        IQueryable<Customer> q = Db.Customers.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var pattern = $"%{query.Search.Trim()}%";
            q = q.Where(c =>
                EF.Functions.ILike(c.FullName, pattern) ||
                EF.Functions.ILike(c.Email, pattern));
        }

        var totalCount = await q.CountAsync(cancellationToken);

        var items = await q
            .OrderBy(c => c.FullName)
            .ThenBy(c => c.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<IReadOnlyList<Customer>> SearchByEmailDomainAsync(
        string emailDomain, CancellationToken cancellationToken)
    {
        var pattern = "%@" + emailDomain.Trim();
        return await Db.Customers
            .FromSql($"""SELECT * FROM "Customers" WHERE "Email" ILIKE {pattern}""")
            .AsNoTracking()
            .OrderBy(c => c.FullName)
            .ToListAsync(cancellationToken);
    }
}