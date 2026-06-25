using SampleApi.WebApi;
using SampleApi.WebApi.Attributes;
using SampleApi.WebApi.Services.Interfaces;

namespace SampleApi.WebApi.Middleware;

public class AuthenticationMiddleware(
    IApiKeyService apiKeyService,
    IOrganizationService organizationService,
    ILogger<AuthenticationMiddleware> logger) : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        var requiresApiKey = context.GetEndpoint()?.Metadata.GetMetadata<RequireApiKeyAttribute>() is not null;

        if (!requiresApiKey)
        {
            logger.LogDebug("Endpoint {Path} does not require authentication, skipping", context.Request.Path);
            await next(context);
            return;
        }

        if (!context.Request.Headers.TryGetValue(Constants.Headers.ApiKey, out var apiKey) || !apiKeyService.IsValid(apiKey!))
        {
            logger.LogWarning("Unauthorized request to {Path} — missing or invalid API key", context.Request.Path);
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return;
        }

        var organization = organizationService.GetByApiKey(apiKey!);

        if (organization is null)
        {
            logger.LogWarning("Authenticated key has no associated organization for {Path}", context.Request.Path);
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return;
        }

        context.Items[Constants.HttpContextItems.Organization] = organization;

        logger.LogInformation("Authenticated as {Organization} for {Path}", organization.Name, context.Request.Path);

        await next(context);
    }
}
