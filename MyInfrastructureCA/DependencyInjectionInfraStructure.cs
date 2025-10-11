using Azure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MyAppcoreCA.Interfaces;
using MyAppcoreCA.Options;
using MyApplicationCA.Contracts.Exceptions;
using MyApplicationCA.Contracts.Logging;
using MyApplicationCA.Contracts.Resilience;
using MyInfrastructureCA.Data;
using MyInfrastructureCA.ExceptionHandling;
using MyInfrastructureCA.Logging;
using MyInfrastructureCA.Repositories;
using MyInfrastructureCA.Resilience;
using MyInfrastructureCA.Services;
using Polly;
using System.Net;

namespace MyInfrastructureCA
{
    public static class DependencyInjectionInfraStructure
    {
        public static IServiceCollection AddInfrastuctureDI(this IServiceCollection services)
        {
            services.AddDbContext<AppDbContext>(
                (provider, options) =>
            options.UseSqlServer(provider.GetRequiredService<IOptionsSnapshot<ConnectionStringOptions>>().Value.DefaultConnection)
            );
            services.AddSingleton<IExceptionResponseFactory, ExceptionResponseFactory>();
            services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            services.AddScoped<IExternalVendorRepository, ExternalVendorRepository>();
            // services.AddSingleton<IResiliencePolicy, PollyResiliencePolicy>();
            services.AddScoped(typeof(IAppLogger<>), typeof(LoggerAdapter<>));
            services.AddHttpClient<ISuperHeroHttpClientService, SuperHeroHttpClientService>(options =>
            {
                options.BaseAddress = new Uri("http://localhost:5118/api/");
            });//.AddResilienceHandler();
            //.AddResilienceHandler("CustomResiliencePipeline",
            //        resilienceBuilder =>
            //        {
            //            resilienceBuilder
            //                .AddRetry(new Polly.Retry.RetryStrategyOptions<HttpResponseMessage>
            //                {
            //                    MaxRetryAttempts=3,
            //                    Delay=TimeSpan.FromSeconds(2),
            //                    BackoffType=DelayBackoffType.Exponential,
            //                    UseJitter=true,
            //                    ShouldHandle=new PredicateBuilder<HttpResponseMessage>()
            //                                .Handle<HttpRequestException>()
            //                                .HandleResult(response => !response.IsSuccessStatusCode),



            //                })
            //                .AddCircuitBreaker(new Polly.CircuitBreaker.CircuitBreakerStrategyOptions<HttpResponseMessage>
            //                {
            //                    FailureRatio=0.5,
            //                    SamplingDuration=TimeSpan.FromSeconds(10),
            //                    MinimumThroughput=8,
            //                    BreakDuration=TimeSpan.FromSeconds(30),
            //                    ShouldHandle=static args => ValueTask.FromResult(args is
            //                    {
            //                        Outcome.Result.StatusCode:
            //                        HttpStatusCode.RequestTimeout or
            //                        HttpStatusCode.TooManyRequests
            //                    })
            //                })
            //                .AddTimeout(TimeSpan.FromSeconds(10));
            //                //.AddFallback(new Polly.Fallback.FallbackStrategyOptions
            //                //{
            //                //    ShouldHandle = new PredicateBuilder.Handle<Exception>(),
            //                //    FallbackAction = _ => ValueTask.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            //                //    {
            //                //        Content = new StringContent("Fallback response")
            //                //    })
            //                //})
            //        });

            return services;

        }
    }
}
