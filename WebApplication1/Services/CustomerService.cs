using Microsoft.EntityFrameworkCore;
using WebApplication1.Classes;
using WebApplication1.Exceptions;
using WebApplication1.Infrastructure.Persistence;
using BankApi.Domain.Entities;
using BankApi.Domain.Enums;

namespace WebApplication1.Services;

public class CustomerService(BankDbContext db) : ICustomerService
{
    public async Task<PagedResponse<CustomerResponse>> GetPageAsync(
        CustomerQuery query, CancellationToken cancellationToken)
    {
        IQueryable<Customer> q = db.Customers.AsNoTracking();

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
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(c => c.ToResponse())
            .ToListAsync(cancellationToken);

        return new PagedResponse<CustomerResponse>(items, query.Page, query.PageSize, totalCount);
    }

    public async Task<CustomerResponse> GetByIdAsync(
        Guid id, CancellationToken cancellationToken)
    {
        var customer = await db.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken)
            ?? throw new NotFoundException("Customer", id);

        return customer.ToResponse();
    }

    public async Task<CustomerResponse> CreateAsync(
        CreateCustomerRequest request, CancellationToken cancellationToken)
    {
        var customer = new Customer
        {
            Id = Guid.NewGuid(),
            FullName = request.FullName,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber,
            AccountBalance = 0,
            CreatedAt = DateTimeOffset.UtcNow
        };

        db.Customers.Add(customer);
        await db.SaveChangesAsync(cancellationToken);

        return customer.ToResponse();
    }

    public async Task UpdateAsync(
        Guid id, UpdateCustomerRequest request, CancellationToken cancellationToken)
    {
        var customer = await db.Customers
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken)
            ?? throw new NotFoundException("Customer", id);

        customer.FullName = request.FullName;
        customer.Email = request.Email;
        customer.PhoneNumber = request.PhoneNumber;

        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(
        Guid id, CancellationToken cancellationToken)
    {
        var customer = await db.Customers
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken)
            ?? throw new NotFoundException("Customer", id);

        if(await db.Accounts.AnyAsync(a => a.CustomerId == id, cancellationToken))
        {
            throw new BusinessRuleException(
                "Cannot delete a customer who still has account.",
                StatusCodes.Status409Conflict);
        }

        db.Customers.Remove(customer);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<CustomerResponse>> SearchByEmailDomainAsync(
        string emailDomain, CancellationToken cancellationToken)
    {
        var pattern = "%@" + emailDomain.Trim();

        return await db.Customers
            .FromSql($"""SELECT * FROM "Customers" WHERE "Email" ILIKE {pattern}""")
            .AsNoTracking()
            .OrderBy(c => c.FullName)
            .Select(c => new CustomerResponse(
                c.Id, c.FullName, c.Email, c.PhoneNumber, c.CreatedAt))
            .ToListAsync(cancellationToken);
    }
}