using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using SupportTicketSystem.Shared.Exceptions;

namespace SupportTicketSystem.WebApi.Filters;

/// <summary>
/// Global exception filter for handling exceptions
/// </summary>
public class GlobalExceptionFilter : IExceptionFilter
{
    private readonly ILogger<GlobalExceptionFilter> _logger;

    public GlobalExceptionFilter(ILogger<GlobalExceptionFilter> logger)
    {
        _logger = logger;
    }

    public void OnException(ExceptionContext context)
    {
        _logger.LogError(context.Exception, "An unhandled exception occurred");

        var response = context.Exception switch
        {
            NotFoundException => new ObjectResult(new { error = context.Exception.Message })
            {
                StatusCode = 404
            },
            DomainException => new ObjectResult(new { error = context.Exception.Message })
            {
                StatusCode = 400
            },
            _ => new ObjectResult(new { error = "An error occurred while processing your request." })
            {
                StatusCode = 500
            }
        };

        context.Result = response;
        context.ExceptionHandled = true;
    }
}

