using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace AddisEats.Api.Middleware
{
public class ExceptionHandlingMiddleware
{
private readonly RequestDelegate _next;
private readonly ILogger<ExceptionHandlingMiddleware> _logger;

public ExceptionHandlingMiddleware(
RequestDelegate next,
ILogger<ExceptionHandlingMiddleware> logger)
{
_next = next;
_logger = logger;
}

public async Task InvokeAsync(HttpContext context)
{
try
{
await _next(context);
}
catch (Exception exception)
{
_logger.LogError(exception,
"Unhandled exception for {Method} {Path}. TraceId: {TraceId}",
context.Request.Method,
context.Request.Path,
context.TraceIdentifier);

int status = exception switch
{
ArgumentException => 400,
UnauthorizedAccessException => 403,
KeyNotFoundException => 404,
_ => 500
};

string code = exception switch
{
ArgumentException => "BAD_ARGUMENT",
UnauthorizedAccessException => "FORBIDDEN",
KeyNotFoundException => "NOT_FOUND",
_ => "INTERNAL_ERROR"
};

var problem = new ProblemDetails
{
Status = status,
Title = status == 500
? "An unexpected server error occurred."
: "The request could not be completed."
};

problem.Extensions["code"] = code;
problem.Extensions["traceId"] = context.TraceIdentifier;

context.Response.Clear();
context.Response.StatusCode = status;
context.Response.ContentType = "application/problem+json";

await context.Response.WriteAsync(
JsonSerializer.Serialize(problem));
}
}
}
}
