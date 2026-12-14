using Microsoft.Extensions.Logging;

namespace AddisEats.Api.Middleware;

public class CorrelationIdMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<CorrelationIdMiddleware> _logger;

    public CorrelationIdMiddleware(
        RequestDelegate next,
        ILogger<CorrelationIdMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var incomingId = context.Request.Headers["X-Correlation-Id"].FirstOrDefault();

        var correlationId =
            !string.IsNullOrWhiteSpace(incomingId) &&
            incomingId.Length <= 128 &&
            !incomingId.Contains('\r') &&
            !incomingId.Contains('\n')
                ? incomingId
                : Guid.NewGuid().ToString("N");

        context.TraceIdentifier = correlationId;
        context.Response.Headers["X-Correlation-Id"] = correlationId;

        using (_logger.BeginScope(new Dictionary<string, object>
        {
            ["CorrelationId"] = correlationId
        }))
        {
            await _next(context);
        }
    }
}
