using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace WebApplication1.Controllers.V1;

public partial class AccountController
{
    [HttpGet("{id:guid}")]
    [SwaggerOperation(summary: "Get an account by id")]
    public async Task<ApiResponse<AccountDto>> GetAccountByIdAsync(Guid id)
        => await Mediator(new GetAccountByIdQuery(id));

    [HttpGet("customer/{customerId:guid}")]
    [SwaggerOperation(summary: "Get all accounts for a customer")]
    public async Task<ApiResponse<IReadOnlyList<AccountDto>>> GetCustomerAccountsAsync(Guid customerId)
        => await Mediator(new GetCustomerAccountsQuery(customerId));
}