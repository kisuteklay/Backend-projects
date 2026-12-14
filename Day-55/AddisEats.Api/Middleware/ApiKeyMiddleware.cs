namespace AddisEats.Api.Middleware;

public class ApiKeyMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IConfiguration _configuration;

    public ApiKeyMiddleware(
        RequestDelegate next,
        IConfiguration configuration)
    {
        _next = next;
        _configuration = configuration;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var suppliedKey = context.Request.Headers["X-Admin-Api-Key"].ToString();
        var expectedKey = _configuration["AdminApiKey"] ?? "dev-admin-key";

        if (string.IsNullOrWhiteSpace(suppliedKey) ||
            suppliedKey != expectedKey)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.ContentType = "application/json";

            await context.Response.WriteAsJsonAsync(new
            {
                error = "A valid admin API key is required."
            });

            return;
        }

        await _next(context);
    }
}
