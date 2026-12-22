namespace BankApi.Domain.Dtos;

public sealed record RegisterDto(Guid UserId, Guid CustomerId, string Email);