using BankApi.Application.Common.Abstractions;
using BankApi.Domain.Entities;
using MediatR;

namespace BankApi.Application.Customers;

public sealed class GetCustomersHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<GetCustomersQuery, PagedDto<CustomerDto>>
{
    public async Task<PagedDto<CustomerDto>> Handle(
        GetCustomersQuery request, CancellationToken cancellationToken)
    {
        var (items, totalCount) = await unitOfWork.Customers.GetPageAsync(request.Filter, cancellationToken);
        var mapped = items.Select(c => c.ToDto()).ToList();
        return new PagedDto<CustomerDto>(mapped, request.Filter.Page, request.Filter.PageSize, totalCount);
    }
}

public sealed class GetCustomerByIdHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<GetCustomerByIdQuery, CustomerDto>
{
    public async Task<CustomerDto> Handle(
        GetCustomerByIdQuery request, CancellationToken cancellationToken)
    {
        var customer = await unitOfWork.Customers.GetByIdAsync(request.Id, cancellationToken)
            ?? throw AppException.NotFound($"Customer '{request.Id}' was not found.");
        return customer.ToDto();
    }
}

public sealed class CreateCustomerHandler(IUnitOfWork unitOfWork, IClock clock)
    : IRequestHandler<CreateCustomerCommand, CustomerDto>
{
    public async Task<CustomerDto> Handle(
        CreateCustomerCommand request, CancellationToken cancellationToken)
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
        return customer.ToDto();
    }
}

public sealed class UpdateCustomerHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateCustomerCommand>
{
    public async Task Handle(
        UpdateCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = await unitOfWork.Customers.GetByIdAsync(request.Id, cancellationToken)
            ?? throw AppException.NotFound($"Customer '{request.Id}' was not found.");

        customer.FullName = request.FullName;
        customer.Email = request.Email;
        customer.PhoneNumber = request.PhoneNumber;
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}

public sealed class DeleteCustomerHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteCustomerCommand>
{
    public async Task Handle(
        DeleteCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = await unitOfWork.Customers.GetByIdAsync(request.Id, cancellationToken)
            ?? throw AppException.NotFound($"Customer '{request.Id}' was not found.");

        if (await unitOfWork.Customers.HasAccountsAsync(request.Id, cancellationToken))
            throw AppException.AlreadyExists("Cannot delete a customer who still has accounts.");

        unitOfWork.Customers.Remove(customer);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}

public sealed class SearchCustomersByEmailDomainHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<SearchCustomersByEmailDomainQuery, IReadOnlyList<CustomerDto>>
{
    public async Task<IReadOnlyList<CustomerDto>> Handle(
        SearchCustomersByEmailDomainQuery request, CancellationToken cancellationToken)
    {
        var list = await unitOfWork.Customers.SearchByEmailDomainAsync(request.EmailDomain, cancellationToken);
        return list.Select(c => c.ToDto()).ToList();
    }
}