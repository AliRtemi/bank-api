using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace WebApplication1.Controllers.V1;

public partial class TransactionController
{
    [HttpGet("account/{accountId:guid}")]
    [SwaggerOperation(summary: "Get the transactions of an account")]
    public async Task<ApiResponse<IReadOnlyList<TransactionDto>>> GetAccountTransactionsAsync(Guid accountId)
        => await Mediator(new GetAccountTransactionsQuery(accountId));
}