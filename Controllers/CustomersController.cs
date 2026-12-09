using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Classes;
using WebApplication1.Services;



namespace WebApplication1.Controllers
{
    /// <summary>Create, read, update and delete bank customers.</summary>
    [ApiController]
    [Route("api/customers")]
    [Produces("application/json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    public sealed class CustomersController(ICustomerService customers) : ControllerBase
    {
        /// <summary>Returns a paged, searchable list of customers.</summary>
        /// <param name="query">Paging and search parameters.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <response code="200">A page of customers.</response>
        /// <response code="400">Invalid paging parameters.</response>

        [HttpGet]
        [ProducesResponseType<PagedResponse<CustomerResponse>>(StatusCodes.Status200OK)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PagedResponse<CustomerResponse>>>
            GetAll([FromQuery] CustomerQuery query, CancellationToken cancellationToken) =>
            await customers.GetPageAsync(query, cancellationToken);

        /// <summary>Gets a single customer by id.</summary>
        /// <param name="id">Customer id.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <response code="200">The customer was found.</response>
        /// <response code="404">The customer does not exist.</response>
        [HttpGet("{id:guid}")]
        [ProducesResponseType<CustomerResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CustomerResponse>> GetById(Guid id, CancellationToken cancellationToken) =>
            await customers.GetByIdAsync(id, cancellationToken);

        /// <summary>Creates a new customer.</summary>
        /// <param name="request">Customer details.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <response code="201">The customer was created.</response>
        /// <response code="400">Invalid customer details.</response>
        [HttpPost]
        [ProducesResponseType<CustomerResponse>(StatusCodes.Status201Created)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<CustomerResponse>> Create(CreateCustomerRequest request, CancellationToken cancellationToken)
        {
            var response = await customers.CreateAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
        }

        /// <summary>Updates an existing customer.</summary>
        /// <param name="id">Customer id.</param>
        /// <param name="request">Updated customer details.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <response code="204">The customer was updated.</response>
        /// <response code="400">Invalid customer details.</response>
        /// <response code="404">The customer does not exist.</response>
        [HttpPut("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CustomerResponse>> Update(Guid id, UpdateCustomerRequest request,
            CancellationToken cancellationToken) { await customers.UpdateAsync(id, request, cancellationToken); return NoContent(); }

        /// <summary>Deletes a customer by id.</summary>
        /// <param name="id">Customer id.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <response code="204">The customer was deleted.</response>
        /// <response code="404">The customer does not exist.</response>
        /// <response code="409">The customer still has accounts.</response>
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken) { await customers.DeleteAsync(id, cancellationToken); return NoContent(); }

        /// <summary>Searches customers by email domain using parameterised raw SQL.</summary>
        /// <param name="emailDomain">Email domain to match (for example bank.local).</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <response code="200">Matching customers.</response>
        /// <response code="400">Missing emailDomain query parameter.</response>
        [HttpGet("search")]
        [ProducesResponseType<IReadOnlyList<CustomerResponse>>(StatusCodes.Status200OK)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IReadOnlyList<CustomerResponse>>> Search(
            [FromQuery, Required] string emailDomain, CancellationToken cancellationToken) =>
            Ok(await customers.SearchByEmailDomainAsync(emailDomain, cancellationToken));
    }
}
