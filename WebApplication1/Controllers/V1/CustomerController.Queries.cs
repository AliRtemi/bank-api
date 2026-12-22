using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace WebApplication1.Controllers.V1;

public partial class CustomerController
{
    [HttpGet]
    [SwaggerOperation(summary: "Get a paged list of customers")]
    public async Task<ApiResponse<PagedDto<CustomerDto>>> GetCustomersAsync([FromQuery] CustomerQuery query)
        => await Mediator(new GetCustomersQuery(query));

    [HttpGet("{customerId:guid}")]
    [SwaggerOperation(summary: "Get a customer by id")]
    public async Task<ApiResponse<CustomerDto>> GetCustomerByIdAsync(Guid customerId)
        => await Mediator(new GetCustomerByIdQuery(customerId));

    [HttpGet("search")]
    [SwaggerOperation(summary: "Search customers by email domain")]
    public async Task<ApiResponse<IReadOnlyList<CustomerDto>>> SearchCustomersAsync([FromQuery, Required] string emailDomain)
        => await Mediator(new SearchCustomersByEmailDomainQuery(emailDomain));
}