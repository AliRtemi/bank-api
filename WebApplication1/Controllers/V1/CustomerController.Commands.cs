using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace WebApplication1.Controllers.V1;

public partial class CustomerController
{
    [HttpPost]
    [SwaggerOperation(summary: "Create a customer")]
    public async Task<ApiResponse<CustomerDto>> CreateCustomerAsync(CreateCustomerCommand command)
        => await Mediator(command);

    [HttpPut]
    [SwaggerOperation(summary: "Update a customer")]
    public async Task<ApiResponse> UpdateCustomerAsync(UpdateCustomerCommand command)
        => await Mediator(command);

    [HttpDelete("{customerId:guid}")]
    [SwaggerOperation(summary: "Delete a customer")]
    public async Task<ApiResponse> DeleteCustomerAsync(Guid customerId)
        => await Mediator(new DeleteCustomerCommand(customerId));
}