using System.ComponentModel.DataAnnotations;

namespace BankApi.Domain.Dtos;

public sealed record CreateCustomerRequest(
    [Required, StringLength(100, MinimumLength = 2)] string FullName,
    [Required, EmailAddress] string Email,
    [Required, Phone] string PhoneNumber
    );

public sealed record UpdateCustomerRequest(
    [Required, StringLength(100, MinimumLength = 2)] string FullName,
    [Required, EmailAddress] string Email,
    [Required, Phone] string PhoneNumber
    );


