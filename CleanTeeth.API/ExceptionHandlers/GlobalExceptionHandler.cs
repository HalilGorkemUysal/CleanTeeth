using CleanTeeth.Application.Exceptions;
using Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace CleanTeeth.API.ExceptionHandlers
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(
            HttpContext context,
            Exception exception,
            CancellationToken cancellationToken)
        {
            int statusCode = StatusCodes.Status500InternalServerError;
            object body = new { message = "Beklenmeyen bir hata oluştu." };

            switch (exception)
            {
                case NotFoundException:
                    statusCode = StatusCodes.Status404NotFound;
                    body = new { message = "Kayıt bulunamadı." };
                    break;

                case CustomValidationException customValidationException:
                    statusCode = StatusCodes.Status400BadRequest;
                    body = customValidationException.ValidationErros;
                    break;

                case BusinessRuleException businessRuleException:
                    statusCode = StatusCodes.Status400BadRequest;
                    body = new { message = businessRuleException.Message };
                    break;
            }

            context.Response.StatusCode = statusCode;
            await context.Response.WriteAsJsonAsync(body, cancellationToken);

            // true: hata işlendi, başka bir handler'a geçilmez.
            return true;
        }
    }
}
