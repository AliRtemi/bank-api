using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using BankApi.Application.Common.Abstractions;
using BankApi.Domain.Entities;
using BankApi.Domain.Enums;

namespace BankApi.Infrastructure.Persistence.Configurations;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.FullName).HasMaxLength(100).IsRequired();
        builder.Property(c => c.Email).HasMaxLength(200).IsRequired();
        builder.Property(c => c.PhoneNumber).HasMaxLength(30).IsRequired();
        builder.Property(c => c.AccountBalance).HasPrecision(18, 2);

        var seedDate = new DateTimeOffset(2025, 1, 1, 0, 0, 0, TimeSpan.Zero);

        builder.HasData(
            new Customer
            {
                Id = Guid.Parse("8f1c2a3e-0b7d-4c55-9a51-1d2e3f4a5b01"),
                FullName = "Demo Customer One",
                Email = "demo1@bank.local",
                PhoneNumber = "+218910000001",
                AccountBalance = 0,
                CreatedAt = seedDate
            },
            new Customer
            {
                Id = Guid.Parse("8f1c2a3e-0b7d-4c55-9a51-1d2e3f4a5b02"),
                FullName = "Demo Customer Two",
                Email = "demo2@bank.local",
                PhoneNumber = "+218910000002",
                AccountBalance = 0,
                CreatedAt = seedDate
            });
    }
}