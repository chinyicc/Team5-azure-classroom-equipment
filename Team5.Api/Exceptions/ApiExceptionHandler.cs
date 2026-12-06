using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Team5.Api.Exceptions
{
    public class ApiExceptionHandler : IExceptionHandler
    {
        private readonly IProblemDetailsService problemDetailsService;
        private readonly IHostEnvironment environment;              // NEW
        private readonly ILogger<ApiExceptionHandler> logger;       // NEW

        public ApiExceptionHandler(IProblemDetailsService problemDetailsService,
                                   IHostEnvironment environment,                 // NEW
                                   ILogger<ApiExceptionHandler> logger)          // NEW
        {
            this.problemDetailsService = problemDetailsService;
            this.environment = environment;                          // NEW
            this.logger = logger;                                    // NEW
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            int statusCode = exception switch
            {
                NotFoundException => StatusCodes.Status404NotFound,            // id doesn't exist
                ArgumentException => StatusCodes.Status400BadRequest,          // invalid data
                AlreadyExistsException => StatusCodes.Status409Conflict,       // duplicate
                InvalidOperationException => StatusCodes.Status409Conflict,    // business rule
                _ => StatusCodes.Status500InternalServerError
            };

            bool isServerError = statusCode == StatusCodes.Status500InternalServerError;   // NEW

            if (isServerError)                                                              // NEW
            {
                logger.LogError(exception, "Unhandled exception on {Path}", httpContext.Request.Path);
            }

            httpContext.Response.StatusCode = statusCode;

            return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                Exception = exception,
                ProblemDetails = new ProblemDetails
                {
                    Status = statusCode,
                    Title = isServerError ? "An unexpected error occurred." : exception.Message,
                    // NEW: full error text, only while developing
                    Detail = isServerError && environment.IsDevelopment() ? exception.ToString() : null
                }
            });
        }
    }
}