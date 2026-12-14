using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace AddisEats.Api.Filters;

public class AuditActionFilter : IActionFilter
{
    private readonly ILogger<AuditActionFilter> _logger;

    public AuditActionFilter(ILogger<AuditActionFilter> logger)
    {
        _logger = logger;
    }

    public void OnActionExecuting(ActionExecutingContext context)
    {
        _logger.LogInformation(
            "Executing action {ActionName}",
            context.ActionDescriptor.DisplayName);
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
        var statusCode = context.Result is IStatusCodeActionResult result
            ? result.StatusCode
            : null;

        _logger.LogInformation(
            "Finished action {ActionName} with status {StatusCode}",
            context.ActionDescriptor.DisplayName,
            statusCode);
    }
}
