using System.Security.Claims;
using BankApi.Application.Common.Abstractions;

namespace WebApplication1.Auth;

public sealed class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    private ClaimsPrincipal? Principal => accessor.HttpContext?.User;

    public Guid UserId =>
        Guid.Parse(Principal!.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public bool IsAdmin =>
        Principal?.IsInRole("Admin") == true;

    public Guid? CustomerId =>
        Guid.TryParse(Principal?.FindFirstValue("customer_id"), out var id) ? id : null;
}