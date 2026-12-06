using CleanTeeth.Application.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace CleanTeeth.API.ExceptionHandlers
{
    public class ValidationExceptionHandler : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(
            HttpContext context,
            Exception exception,
            CancellationToken cancellationToken)
        {
            if (exception is not CustomValidationException customValidationException)
            {
                return false;
            }

            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsJsonAsync(
                customValidationException.ValidationErros, cancellationToken);

            return true;
        }
    }
}
