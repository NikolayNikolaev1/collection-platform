namespace CollectionPlatform.Api.Shared.Hosting;

using CollectionPlatform.Api.Shared.Discovery;
using CollectionPlatform.Api.Shared.Exceptions;
using CollectionPlatform.Api.Shared.OpenApi;

internal static class ApiHostExtensions
{
    public static WebApplicationBuilder AddApiHost(this WebApplicationBuilder builder)
    {
        builder.Services.AddAuthorization();
        builder.Services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
                policy.WithOrigins("http://localhost:4200")
                    .AllowAnyHeader()
                    .AllowAnyMethod());
        });

        builder.Services.AddProblemDetails();
        builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
        builder.Services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
            options.AddOperationTransformer<BearerSecurityRequirementTransformer>();
        });
        builder.Services.AddDiscoveredServices();

        return builder;
    }
}
