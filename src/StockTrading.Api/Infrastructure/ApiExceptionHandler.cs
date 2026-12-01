using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using StockTrading.Api.Exceptions;
using StockTrading.Api.Importing;

namespace StockTrading.Api.Infrastructure;

/// <summary>
/// Turns the application exceptions into ProblemDetails responses, so controllers do not need try/catch blocks.
/// Unknown exceptions are left to the default handler (HTTP 500).
/// </summary>
public sealed class ApiExceptionHandler(IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    #region TryHandleAsync
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        ProblemDetails? problemDetails = _toProblemDetails(exception);
        if (problemDetails is null)
        {
            return false;
        }

        httpContext.Response.StatusCode = problemDetails.Status ?? StatusCodes.Status400BadRequest;

        ProblemDetailsContext context = new()
        {
            HttpContext = httpContext,
            ProblemDetails = problemDetails,
            Exception = exception
        };

        return await problemDetailsService.TryWriteAsync(context);
    }
    #endregion

    #region _toProblemDetails
    private static ProblemDetails? _toProblemDetails(Exception exception)
    {
        return exception switch
        {
            RequestValidationException validationException => new ValidationProblemDetails(validationException.Errors)
            {
                Title = "Validation failed",
                Status = StatusCodes.Status400BadRequest
            },
            ImportFormatException importFormatException => new ProblemDetails
            {
                Title = "Invalid file",
                Detail = importFormatException.Message,
                Status = StatusCodes.Status400BadRequest
            },
            NotFoundException notFoundException => new ProblemDetails
            {
                Title = "Not found",
                Detail = notFoundException.Message,
                Status = StatusCodes.Status404NotFound
            },
            ConflictException conflictException => new ProblemDetails
            {
                Title = "Conflict",
                Detail = conflictException.Message,
                Status = StatusCodes.Status409Conflict
            },
            _ => null
        };
    }
    #endregion
}
