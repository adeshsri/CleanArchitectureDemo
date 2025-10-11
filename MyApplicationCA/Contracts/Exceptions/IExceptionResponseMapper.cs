namespace MyApplicationCA.Contracts.Exceptions
{
    public interface IExceptionResponseMapper
    {
        bool CanHandle(Exception exception);
        ErrorDetails Map(Exception exception);
    }
}
