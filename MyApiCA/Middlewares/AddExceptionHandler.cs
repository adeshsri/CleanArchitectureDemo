using Microsoft.AspNetCore.Diagnostics;
using MyApplicationCA.Contracts.Exceptions;

namespace MyApiCA.Middlewares
{
    public class AddExceptionHandler(IExceptionResponseFactory exceptionResponseFactory) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            httpContext.Response.ContentType = "application/json";
            httpContext.Response.StatusCode=StatusCodes.Status500InternalServerError;
            var erObj = exceptionResponseFactory.Create(exception);
            await httpContext.Response.WriteAsJsonAsync(erObj, cancellationToken);

            return true;

        }
    }
}
