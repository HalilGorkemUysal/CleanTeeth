using CleanTeeth.Application.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace CleanTeeth.API.ExceptionHandlers
{
    public class NotFoundExceptionHandler : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(
            HttpContext context,
            Exception exception,
            CancellationToken cancellationToken)
        {
            if (exception is not NotFoundException)
            {
                return false; // bu handler'ın işi değil, sıradakine geç
            }

            context.Response.StatusCode = StatusCodes.Status404NotFound;
            await context.Response.WriteAsJsonAsync(
                new { message = "Kayıt bulunamadı." }, cancellationToken);

            return true;
        }
    }
}
