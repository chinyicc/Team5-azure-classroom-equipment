using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Team5.Api.Exceptions
{
    public class ApiExceptionHandler : IExceptionHandler
    {
        private readonly IProblemDetailsService problemDetailsService;
        private readonly IHostEnvironment environment;           
        private readonly ILogger<ApiExceptionHandler> logger;    

        public ApiExceptionHandler(IProblemDetailsService problemDetailsService,
                                   IHostEnvironment environment,             
                                   ILogger<ApiExceptionHandler> logger)         
        {
            this.problemDetailsService = problemDetailsService;
            this.environment = environment;                         
            this.logger = logger;                                  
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

            bool isServerError = statusCode == StatusCodes.Status500InternalServerError;  

            if (isServerError)                                                         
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
                    Detail = isServerError && environment.IsDevelopment() ? exception.ToString() : null
                }
            });
        }
    }
}