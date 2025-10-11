using Microsoft.Extensions.Logging;
using MyApplicationCA.Contracts.Logging;

namespace MyInfrastructureCA.Logging
{
    public class LoggerAdapter<T>  : IAppLogger<T>  
    {
        private readonly ILogger<T> _logger;

        public LoggerAdapter(ILoggerFactory loggerFactory)
        {
            _logger=loggerFactory.CreateLogger<T>();
        }
        public void LogErrors(string message, params object[] args)
        {
            _logger.LogError(message, args);
        }

        public void LogInformation(string message, params object[] args)
        {
            _logger.LogInformation(message, args);
        }

        public void LogWarnings(string message, params object[] args)
        {
            _logger.LogWarning(message, args);
        }
    }
}
