using MyApplicationCA.Contracts.Exceptions;
using MyApplicationCA.Models.Exception;
using System.Runtime.CompilerServices;

namespace MyInfrastructureCA.ExceptionHandling
{
    public class ExceptionResponseFactory(IEnumerable<IExceptionResponseMapper> mappers) : IExceptionResponseFactory
    {
        public ErrorDetails Create(Exception ex)
        {
            return mappers.FirstOrDefault(x => x.CanHandle(ex))?.Map(ex);
        }
    }
}
