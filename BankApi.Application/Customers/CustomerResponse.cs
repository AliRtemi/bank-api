using System.ComponentModel.DataAnnotations;
using BankApi.Domain.Entities;
using BankApi.Domain.Enums;

namespace BankApi.Application.Customers;
    public sealed record CustomerResponse
    (Guid Id,
    string FullName,
    string Email,
    string PhoneNumber,
    DateTimeOffset CreatedAt
        );

    public static class CustomerMappings
    {
        public static CustomerResponse ToResponse(this Customer customer) =>
            new(
                customer.Id,
                customer.FullName,
                customer.Email,
                customer.PhoneNumber,
                customer.CreatedAt);
    }

    public sealed class CustomerQuery
    {
        [Range(1, int.MaxValue)] public int Page { get; init; } = 1;
        [Range(1, 100)] public int PageSize { get; init; } = 20;
        public string? Search {  get; init; }
    }

    public sealed record PagedResponse<T>(
        IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount);
