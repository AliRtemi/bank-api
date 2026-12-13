using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using BankApi.Application.Common.Abstractions;
using BankApi.Domain.Entities;
using BankApi.Domain.Enums;

namespace BankApi.Infrastructure.Persistence.Configurations;

public class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.HasKey(a => a.Id);
        builder.Property(a => a.AccountNumber).HasMaxLength(12).IsRequired();
        builder.Property(a => a.Balance).HasPrecision(18, 2);
        builder.Property(a => a.Type).HasConversion<string>().HasMaxLength(20);
        builder.Property(a => a.Status).HasConversion<string>().HasMaxLength(20);

        builder.HasOne(a => a.Customer)
            .WithMany(c => c.Accounts)
            .HasForeignKey(a => a.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(a => a.AccountNumber).IsUnique();
        builder.Property(a => a.Version).IsRowVersion();

        var seedDate = new DateTimeOffset(2025, 1, 1, 0, 0, 0, TimeSpan.Zero);

        builder.HasData(
            new
            {
                Id = Guid.Parse("a11c2a3e-0b7d-4c55-9a51-1d2e3f4a5b01"),
                AccountNumber = "100000000001",
                CustomerId = Guid.Parse("8f1c2a3e-0b7d-4c55-9a51-1d2e3f4a5b01"),
                Type = AccountType.Checking,
                Balance = 1000.00m,
                Status = AccountStatus.Active,
                OpenedAt = seedDate
            },
            new
            {
                Id = Guid.Parse("a11c2a3e-0b7d-4c55-9a51-1d2e3f4a5b02"),
                AccountNumber = "100000000002",
                CustomerId = Guid.Parse("8f1c2a3e-0b7d-4c55-9a51-1d2e3f4a5b01"),
                Type = AccountType.Savings,
                Balance = 2500.00m,
                Status = AccountStatus.Active,
                OpenedAt = seedDate
            },
            new
            {
                Id = Guid.Parse("a11c2a3e-0b7d-4c55-9a51-1d2e3f4a5b03"),
                AccountNumber = "100000000003",
                CustomerId = Guid.Parse("8f1c2a3e-0b7d-4c55-9a51-1d2e3f4a5b02"),
                Type = AccountType.Checking,
                Balance = 500.00m,
                Status = AccountStatus.Active,
                OpenedAt = seedDate
            });
    }
}