using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MyApplicationCA.Contracts.Logging;
using Polly;
using Polly.CircuitBreaker;
using Polly.Retry;
using System;
using System.Net;
namespace MyInfrastructureCA.Resilience
{
    public static class ResilencePipeline
    {
        
        public static IServiceCollection AddResilienceStrategy(this IServiceCollection services)
        {
            
            services.AddResiliencePipeline("CustomResiliencePipeline",
                    resilienceBuilder =>
                    {
                        resilienceBuilder
                            .AddRetry(new RetryStrategyOptions
                            {
                                MaxRetryAttempts=3,
                                Delay=TimeSpan.FromSeconds(2),
                                BackoffType=DelayBackoffType.Exponential,
                                UseJitter=true,
                                ShouldHandle=new PredicateBuilder()
                                            .Handle<HttpRequestException>()                      
                                            


                            })
                            .AddCircuitBreaker(new CircuitBreakerStrategyOptions
                            {
                                FailureRatio=0.5,
                                SamplingDuration=TimeSpan.FromSeconds(10),
                                MinimumThroughput=8,
                                BreakDuration=TimeSpan.FromSeconds(30),
                                ShouldHandle= args =>
                                {
                                    if (args.Outcome.Exception is TimeoutException)
                                        return ValueTask.FromResult(true);

                                    if (args.Outcome.Result is HttpResponseMessage response)
                                        return ValueTask.FromResult((int)response.StatusCode >= 500);

                                    return ValueTask.FromResult(false);
                                }
                            });


                    });

            return services;
        }
    }
}
