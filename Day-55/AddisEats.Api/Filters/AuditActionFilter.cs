using Microsoft.AspNetCore.Mvc.Filters;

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
            "Executing action {ActionName} with arguments {@Arguments}",
            context.ActionDescriptor.DisplayName,
            context.ActionArguments);
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
        var statusCode = context.Result is Microsoft.AspNetCore.Mvc.ObjectResult result
            ? result.StatusCode
            : null;

        _logger.LogInformation(
            "Finished action {ActionName}. Status: {StatusCode}",
            context.ActionDescriptor.DisplayName,
            statusCode);
    }
}
