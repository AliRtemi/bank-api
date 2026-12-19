using BankApi.Domain.Enums;

namespace BankApi.Domain.Entities;

public class User : IEntity
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public Guid? CustomerId { get; set; }
    public Customer? Customer { get; set; }
}