using Application.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace BarberSoft.Middleware
{
    // Único lugar que traduce las excepciones de la aplicación a códigos HTTP.
    // Así los controllers no necesitan try/catch y todos los errores tienen la forma { "message": "..." }.
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            var (statusCode, message) = exception switch
            {
                NotFoundException => (StatusCodes.Status404NotFound, exception.Message),
                BusinessRuleException => (StatusCodes.Status400BadRequest, exception.Message),
                ForbiddenException => (StatusCodes.Status403Forbidden, exception.Message),
                ConflictException => (StatusCodes.Status409Conflict, exception.Message),
                UnauthorizedException => (StatusCodes.Status401Unauthorized, exception.Message),
                _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.")
            };

            // Los errores no previstos se registran completos; al cliente solo le llega un mensaje genérico.
            if (statusCode == StatusCodes.Status500InternalServerError)
                _logger.LogError(exception, "Unhandled exception while processing {Path}", httpContext.Request.Path);

            httpContext.Response.StatusCode = statusCode;
            await httpContext.Response.WriteAsJsonAsync(new { message }, cancellationToken);

            return true;
        }
    }
}
