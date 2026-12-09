using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Classes;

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


