using eCommerce.SharedLibrary.Logs;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using CartApi.Application.Services;
using Polly;
using Polly.Retry;
using CartApi.Application.Interfaces;
using eCommerce.SharedLibrary.DTOs;

namespace CartApi.Application.DependencyInjection
{
    public static class ServiceContainer
    {
        public static IServiceCollection AddApplicationService(this IServiceCollection services, IConfiguration config)
        {
            services.AddHttpClient<ICartService, CartService>(options =>
            {
                options.BaseAddress = new Uri(config["ApiGateway:BaseAddress"]!);
                options.Timeout = TimeSpan.FromSeconds(1);
            });

            // Define retry strategy for ProductDTO
            var productRetryStrategy = new RetryStrategyOptions<ProductDTO>
            {
                ShouldHandle = new PredicateBuilder<ProductDTO>().Handle<TaskCanceledException>(),
                BackoffType = DelayBackoffType.Constant,
                UseJitter = true,
                MaxRetryAttempts = 3,
                Delay = TimeSpan.FromMilliseconds(500),
                OnRetry = args =>
                {
                    string message = $"OnRetry, Attempt: {args.AttemptNumber} Outcome {args.Outcome}";
                    LogException.LogToConsole(message);
                    LogException.LogToDebugger(message);
                    return ValueTask.CompletedTask;
                }
            };

            // Define retry strategy for AppUserDTO
            var userRetryStrategy = new RetryStrategyOptions<AppUserDTO>
            {
                ShouldHandle = new PredicateBuilder<AppUserDTO>().Handle<TaskCanceledException>(),
                BackoffType = DelayBackoffType.Constant,
                UseJitter = true,
                MaxRetryAttempts = 3,
                Delay = TimeSpan.FromMilliseconds(500),
                OnRetry = args =>
                {
                    string message = $"OnRetry, Attempt: {args.AttemptNumber} Outcome {args.Outcome}";
                    LogException.LogToConsole(message);
                    LogException.LogToDebugger(message);
                    return ValueTask.CompletedTask;
                }
            };

            // Add typed pipelines
            services.AddResiliencePipeline<string, ProductDTO>("my-retry-pipeline-product", builder =>
            {
                builder.AddRetry(productRetryStrategy);
            });

            services.AddResiliencePipeline<string, AppUserDTO>("my-retry-pipeline-user", builder =>
            {
                builder.AddRetry(userRetryStrategy);
            });

            return services;
        }
    }
}