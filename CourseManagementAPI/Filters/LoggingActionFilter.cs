using Microsoft.AspNetCore.Mvc.Filters;
using System.Text.Json;

public class LoggingActionFilter : IActionFilter
{
    private readonly ILoggerService _logger;

    public LoggingActionFilter(ILoggerService logger) => _logger = logger;

    public void OnActionExecuting(ActionExecutingContext context)
    {
        var route = $"{context.HttpContext.Request.Method} {context.HttpContext.Request.Path}";
        var body = context.ActionArguments.Count > 0
            ? JsonSerializer.Serialize(context.ActionArguments)
            : string.Empty;
        _logger.LogInfo($"Executing: {route}. Body: {body}");
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
        var route = $"{context.HttpContext.Request.Method} {context.HttpContext.Request.Path}";
        if (context.Exception != null)
            _logger.LogError($"Exception in {route}", context.Exception);
        else
            _logger.LogInfo($"Executed: {route}. Status: {context.HttpContext.Response.StatusCode}");
    }
}
