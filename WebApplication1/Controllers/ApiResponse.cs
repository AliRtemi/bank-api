using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace WebApplication1.Controllers;

public class ApiResponse<TValue> : IConvertToActionResult
{
    private readonly ActionResult? _result;
    private readonly TValue? _value;

    public ApiResponse(TValue value) => _value = value;
    public ApiResponse(ActionResult result) => _result = result;

    public static implicit operator ApiResponse<TValue>(TValue value) => new(value);
    public static implicit operator ApiResponse<TValue>(ActionResult result) => new(result);

    IActionResult IConvertToActionResult.Convert() =>
        _result ?? new ObjectResult(_value)
        {
            DeclaredType = typeof(TValue),
            StatusCode = StatusCodes.Status200OK
        };
}

public class ApiResponse : IConvertToActionResult
{
    private readonly ActionResult _result;
    public ApiResponse(ActionResult result) => _result = result;
    public static implicit operator ApiResponse(ActionResult result) => new(result);
    IActionResult IConvertToActionResult.Convert() => _result;
}