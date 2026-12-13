using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using BankApi.Application.Common.Abstractions;
using BankApi.Domain.Entities;
using BankApi.Domain.Enums;

namespace BankApi.Infrastructure.Persistence.Configurations;

public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Type).HasConversion<string>().HasMaxLength(20);
        builder.Property(t => t.Amount).HasPrecision(18, 2);
        builder.Property(t => t.BalanceAfter).HasPrecision(18, 2);
        builder.Property(t => t.Reference).HasMaxLength(200);

        builder.HasOne(t => t.Account)
            .WithMany(a => a.Transactions)
            .HasForeignKey(t => t.AccountId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(t => new { t.AccountId, t.CreatedAt });

        var seedDate = new DateTimeOffset(2025, 1, 1, 0, 0, 0, TimeSpan.Zero);

        builder.HasData(
            new
            {
                Id = Guid.Parse("b11c2a3e-0b7d-4c55-9a51-1d2e3f4a5b01"),
                AccountId = Guid.Parse("a11c2a3e-0b7d-4c55-9a51-1d2e3f4a5b01"),
                Type = TransactionType.Deposit,
                Amount = 1000.00m,
                BalanceAfter = 1000.00m,
                Reference = "Opening deposit",
                CreatedAt = seedDate
            },
            new
            {
                Id = Guid.Parse("b11c2a3e-0b7d-4c55-9a51-1d2e3f4a5b02"),
                AccountId = Guid.Parse("a11c2a3e-0b7d-4c55-9a51-1d2e3f4a5b02"),
                Type = TransactionType.Deposit,
                Amount = 2500.00m,
                BalanceAfter = 2500.00m,
                Reference = "Opening deposit",
                CreatedAt = seedDate
            },
            new
            {
                Id = Guid.Parse("b11c2a3e-0b7d-4c55-9a51-1d2e3f4a5b03"),
                AccountId = Guid.Parse("a11c2a3e-0b7d-4c55-9a51-1d2e3f4a5b03"),
                Type = TransactionType.Deposit,
                Amount = 500.00m,
                BalanceAfter = 500.00m,
                Reference = "Opening deposit",
                CreatedAt = seedDate
            });
    }
}