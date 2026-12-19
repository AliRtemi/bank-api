using BankApi.Application.Common.Absteraction;
using BankApi.Application.Common.Abstractions;
using BankApi.Application.Common.Exceptions;
using BankApi.Domain.Entities;

namespace BankApi.Application.Customers;

public class CustomerService(IUnitOfWork unitOfWork, IClock clock) : ICustomerService
{
    public async Task<PagedResponse<CustomerResponse>> GetPageAsync(
        CustomerQuery query, CancellationToken cancellationToken)
    {
        var (items, totalCount) = await unitOfWork.Customers.GetPageAsync(query, cancellationToken);

        var mapped = items.Select(c => c.ToResponse()).ToList();

        return new PagedResponse<CustomerResponse>(mapped, query.Page, query.PageSize, totalCount);
    }

    public async Task<CustomerResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var customer = await unitOfWork.Customers.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundExceptions("Customer", id);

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
            CreatedAt = clock.UtcNow
        };

        unitOfWork.Customers.Add(customer);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return customer.ToResponse();
    }

    public async Task UpdateAsync(
        Guid id, UpdateCustomerRequest request, CancellationToken cancellationToken)
    {
        var customer = await unitOfWork.Customers.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundExceptions("Customer", id);

        customer.FullName = request.FullName;
        customer.Email = request.Email;
        customer.PhoneNumber = request.PhoneNumber;

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var customer = await unitOfWork.Customers.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundExceptions("Customer", id);

        if (await unitOfWork.Customers.HasAccountsAsync(id, cancellationToken))
        {
            throw new BusinessRuleException(
                "Cannot delete a customer who still has accounts.",
                409);
        }

        unitOfWork.Customers.Remove(customer);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<CustomerResponse>> SearchByEmailDomainAsync(
        string emailDomain, CancellationToken cancellationToken)
    {
        var list = await unitOfWork.Customers.SearchByEmailDomainAsync(emailDomain, cancellationToken);
        return list.Select(c => c.ToResponse()).ToList();
    }
}