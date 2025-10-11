using Microsoft.AspNetCore.Http;
using MyApplicationCA.Contracts.Exceptions;


namespace MyApplicationCA.Models.Exception
{
    public class NotFoundException : IExceptionResponseMapper
    {
        public bool CanHandle(System.Exception exception)
        {
            return exception is NotFoundException;
        }

        public ErrorDetails Map(System.Exception exception)
        {
            var mapObj = new ErrorDetails()
            {
                Title = "Not found",
                StatusCode = StatusCodes.Status404NotFound,
                ErrorMessage = exception.Message
            };
            return mapObj;
        }
    }
}
