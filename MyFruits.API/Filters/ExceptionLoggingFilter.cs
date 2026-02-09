using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;

namespace MyFruits.API.Filters;

/// <summary>
/// Optional filter to log controller-level exceptions before the global middleware handles them.
/// </summary>
public class ExceptionLoggingFilter : IExceptionFilter
{
    private readonly ILogger<ExceptionLoggingFilter> _logger;

    public ExceptionLoggingFilter(ILogger<ExceptionLoggingFilter> logger)
    {
        _logger = logger;
    }

    public void OnException(ExceptionContext context)
    {
        _logger.LogError(context.Exception, "Exception captured by filter");
        context.Result = new StatusCodeResult(StatusCodes.Status500InternalServerError);
    }
}
