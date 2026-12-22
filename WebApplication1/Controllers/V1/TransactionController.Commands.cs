using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace WebApplication1.Controllers.V1;

public partial class TransactionController
{
    [HttpPost("deposit")]
    [SwaggerOperation(summary: "Deposit money into an account")]
    public async Task<ApiResponse<TransactionDto>> DepositAsync(DepositCommand command)
        => await Mediator(command);

    [HttpPost("withdraw")]
    [SwaggerOperation(summary: "Withdraw money from an account")]
    public async Task<ApiResponse<TransactionDto>> WithdrawAsync(WithdrawCommand command)
        => await Mediator(command);

    [HttpPost("transfer")]
    [SwaggerOperation(summary: "Transfer money between two accounts")]
    public async Task<ApiResponse<IReadOnlyList<TransactionDto>>> TransferAsync(TransferCommand command)
        => await Mediator(command);
}