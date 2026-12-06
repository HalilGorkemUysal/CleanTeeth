using Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace CleanTeeth.API.ExceptionHandlers
{
    public class BusinessRuleExceptionHandler : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(
            HttpContext context,
            Exception exception,
            CancellationToken cancellationToken)
        {
            if (exception is not BusinessRuleException businessRuleException)
            {
                return false;
            }

            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsJsonAsync(
                new { message = businessRuleException.Message }, cancellationToken);

            return true;
        }
    }
}
