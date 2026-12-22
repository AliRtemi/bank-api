using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;
using WebApplication1.Controllers;

namespace WebApplication1;

public class UnwrapApiResponseFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var type = context.MethodInfo.ReturnType;
        if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Task<>))
            type = type.GetGenericArguments()[0];

        if (!type.IsGenericType || type.GetGenericTypeDefinition() != typeof(ApiResponse<>))
            return;

        var schema = context.SchemaGenerator.GenerateSchema(
            type.GetGenericArguments()[0], context.SchemaRepository);

        if (operation.Responses is not null
            && operation.Responses.TryGetValue("200", out var response)
            && response.Content is not null)
        {
            foreach (var media in response.Content.Values)
                media.Schema = schema;
        }
    }
}