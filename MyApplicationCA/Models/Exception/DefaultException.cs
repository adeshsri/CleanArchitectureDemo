using Microsoft.AspNetCore.Http;
using MyApplicationCA.Contracts.Exceptions;

namespace MyApplicationCA.Models.Exception
{
    public class DefaultException : IExceptionResponseMapper
    {
        public bool CanHandle(System.Exception exception)
        {
            return true;
        }

        public ErrorDetails Map(System.Exception exception)
        {
            var mapObj = new ErrorDetails()
            {
                Title = "Something went wrong.",
                StatusCode = StatusCodes.Status500InternalServerError,
                ErrorMessage = "Please contact administrator."
            };
            return mapObj;

        }
    }
}
