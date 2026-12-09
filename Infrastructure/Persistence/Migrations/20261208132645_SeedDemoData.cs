using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WebApplication1.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedDemoData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "Id", "AccountBalance", "CreatedAt", "Email", "FullName", "PhoneNumber" },
                values: new object[,]
                {
                    { new Guid("8f1c2a3e-0b7d-4c55-9a51-1d2e3f4a5b01"), 0m, new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "demo1@bank.local", "Demo Customer One", "+218910000001" },
                    { new Guid("8f1c2a3e-0b7d-4c55-9a51-1d2e3f4a5b02"), 0m, new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "demo2@bank.local", "Demo Customer Two", "+218910000002" }
                });

            migrationBuilder.InsertData(
                table: "Accounts",
                columns: new[] { "Id", "AccountNumber", "Balance", "CustomerId", "OpenedAt", "Status", "Type" },
                values: new object[,]
                {
                    { new Guid("a11c2a3e-0b7d-4c55-9a51-1d2e3f4a5b01"), "100000000001", 1000.00m, new Guid("8f1c2a3e-0b7d-4c55-9a51-1d2e3f4a5b01"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Active", "Checking" },
                    { new Guid("a11c2a3e-0b7d-4c55-9a51-1d2e3f4a5b02"), "100000000002", 2500.00m, new Guid("8f1c2a3e-0b7d-4c55-9a51-1d2e3f4a5b01"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Active", "Savings" },
                    { new Guid("a11c2a3e-0b7d-4c55-9a51-1d2e3f4a5b03"), "100000000003", 500.00m, new Guid("8f1c2a3e-0b7d-4c55-9a51-1d2e3f4a5b02"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Active", "Checking" }
                });

            migrationBuilder.InsertData(
                table: "Transactions",
                columns: new[] { "Id", "AccountId", "Amount", "BalanceAfter", "CreatedAt", "Reference", "Type" },
                values: new object[,]
                {
                    { new Guid("b11c2a3e-0b7d-4c55-9a51-1d2e3f4a5b01"), new Guid("a11c2a3e-0b7d-4c55-9a51-1d2e3f4a5b01"), 1000.00m, 1000.00m, new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Opening deposit", "Deposit" },
                    { new Guid("b11c2a3e-0b7d-4c55-9a51-1d2e3f4a5b02"), new Guid("a11c2a3e-0b7d-4c55-9a51-1d2e3f4a5b02"), 2500.00m, 2500.00m, new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Opening deposit", "Deposit" },
                    { new Guid("b11c2a3e-0b7d-4c55-9a51-1d2e3f4a5b03"), new Guid("a11c2a3e-0b7d-4c55-9a51-1d2e3f4a5b03"), 500.00m, 500.00m, new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Opening deposit", "Deposit" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: new Guid("b11c2a3e-0b7d-4c55-9a51-1d2e3f4a5b01"));

            migrationBuilder.DeleteData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: new Guid("b11c2a3e-0b7d-4c55-9a51-1d2e3f4a5b02"));

            migrationBuilder.DeleteData(
                table: "Transactions",
                keyColumn: "Id",
                keyValue: new Guid("b11c2a3e-0b7d-4c55-9a51-1d2e3f4a5b03"));

            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: new Guid("a11c2a3e-0b7d-4c55-9a51-1d2e3f4a5b01"));

            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: new Guid("a11c2a3e-0b7d-4c55-9a51-1d2e3f4a5b02"));

            migrationBuilder.DeleteData(
                table: "Accounts",
                keyColumn: "Id",
                keyValue: new Guid("a11c2a3e-0b7d-4c55-9a51-1d2e3f4a5b03"));

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: new Guid("8f1c2a3e-0b7d-4c55-9a51-1d2e3f4a5b01"));

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: new Guid("8f1c2a3e-0b7d-4c55-9a51-1d2e3f4a5b02"));
        }
    }
}
