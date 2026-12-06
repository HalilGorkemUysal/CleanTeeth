using Microsoft.AspNetCore.Diagnostics;

namespace CleanTeeth.API.ExceptionHandlers
{
    // Diğer handler'ların hiçbiri işlemediyse en son burası çalışır.
    public class GlobalExceptionHandler : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(
            HttpContext context,
            Exception exception,
            CancellationToken cancellationToken)
        {
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(
                new { message = "Beklenmeyen bir hata oluştu." }, cancellationToken);

            return true;
        }
    }
}
