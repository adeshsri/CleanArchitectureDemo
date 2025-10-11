

namespace MyApplicationCA.Contracts.Exceptions
{
    public interface IExceptionResponseFactory
    {
        ErrorDetails Create(Exception ex);
    }
}
