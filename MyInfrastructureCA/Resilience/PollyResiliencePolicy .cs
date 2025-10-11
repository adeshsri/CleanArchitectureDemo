
using MyApplicationCA.Contracts.Logging;
using MyApplicationCA.Contracts.Resilience;
using Polly;
using Polly.Wrap;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyInfrastructureCA.Resilience
{
    public class PollyResiliencePolicy : IResiliencePolicy
    {
        private readonly AsyncPolicyWrap _policyWrap;
        private readonly IAppLogger<PollyResiliencePolicy> _appLogger;

        public PollyResiliencePolicy(IAppLogger<PollyResiliencePolicy> appLogger)
        {
            _appLogger=appLogger;
            var retryPolicy = Policy
            .Handle<Exception>()
            .WaitAndRetryAsync(3, attempt => TimeSpan.FromSeconds(Math.Pow(2, attempt)));

            //var circuitBreakerPolicy = Policy
            //.Handle<Exception>()
            //.CircuitBreakerAsync(2, TimeSpan.FromSeconds(60));
            var circuitBreakerPolicy = Policy
            .Handle<Exception>()
            .CircuitBreakerAsync(
                exceptionsAllowedBeforeBreaking: 2,
                durationOfBreak: TimeSpan.FromSeconds(60),
                onBreak: (ex, breakDelay) => _appLogger.LogInformation($"Circuit broken: {ex.Message}"),
                onReset: () => _appLogger.LogInformation("Circuit reset"),
                onHalfOpen: () => _appLogger.LogInformation("Circuit half-open"));

    //        var fallbackPolicy = Policy
    //.Handle<Exception>()
    //.FallbackAsync(
    //    fallbackValue: "Service unavailable. Please try again later.",
    //    onFallbackAsync: (exception, context) =>
    //    {
    //        Console.WriteLine("Fallback triggered due to: {Exception}", exception.Message);
    //        return Task.CompletedTask;
    //    });
            _policyWrap = Policy.WrapAsync(retryPolicy, circuitBreakerPolicy);
        }
        public async Task<T> ExecuteAsync<T>(Func<Task<T>> action)
        {
            return await _policyWrap.ExecuteAsync(action);
        }
    }
}
