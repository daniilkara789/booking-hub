using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using BookingHub.Application.Localization;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace BookingHub.Api.OpenApi
{
    /// <summary>
    /// Adds the choice of the response language to every operation in Swagger UI
    /// </summary>
    public sealed class LanguageHeaderTransformer : IOpenApiOperationTransformer
    {
        public Task TransformAsync(
            OpenApiOperation operation,
            OpenApiOperationTransformerContext context,
            CancellationToken cancellationToken)
        {
            operation.Parameters ??= new List<IOpenApiParameter>();
            operation.Parameters.Add(new OpenApiParameter
            {
                Name = "Accept-Language",
                In = ParameterLocation.Header,
                Description = "Language of the catalog and of the error messages",
                Schema = new OpenApiSchema
                {
                    Type = JsonSchemaType.String,
                    Default = SupportedLanguages.DEFAULT,
                    Enum = new List<JsonNode> { SupportedLanguages.RUSSIAN, SupportedLanguages.ENGLISH }
                }
            });

            return Task.CompletedTask;
        }
    }
}
