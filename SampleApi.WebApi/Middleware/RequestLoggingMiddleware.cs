using Serilog.Context;
using SampleApi.WebApi.Extensions;

namespace SampleApi.WebApi.Middleware;

public class RequestLoggingMiddleware(ILogger<RequestLoggingMiddleware> logger) : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        using (LogContext.PushProperty("RequestId", context.TraceIdentifier))
        using (LogContext.PushProperty("Organization", context.Organization()?.Name ?? "unauthenticated"))
        {
            logger.LogInformation("Request started {Method} {Path}", context.Request.Method, context.Request.Path);

            await next(context);

            logger.LogInformation("Request completed {Method} {Path} responded {StatusCode}",
                context.Request.Method, context.Request.Path, context.Response.StatusCode);
        }
    }
}
