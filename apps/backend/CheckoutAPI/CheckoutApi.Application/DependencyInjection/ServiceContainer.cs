using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Polly;
using Polly.Retry;
using CheckoutApi.Application.Services;
//using CartApi.Application.DTOs;
//using ProductApi.Application.DTOs;
using eCommerce.SharedLibrary.DTOs;
using CartApi.Application.DTOs;

namespace CheckoutAPI.Application.DependencyInjection
{
    public static class ServiceContainer
    {
        public static IServiceCollection AddApplicationService(this IServiceCollection services, IConfiguration config)
        {
            services.AddHttpClient<CheckoutService>(options =>
            {
                options.BaseAddress = new Uri(config["ApiGateway:BaseAddress"]!);
                options.Timeout = TimeSpan.FromSeconds(10);
            });

            // Retry strategy for CartDTO (restoring original)
            var cartRetryStrategy = new RetryStrategyOptions<CartDTO>
            {
                ShouldHandle = new PredicateBuilder<CartDTO>()
                    .Handle<HttpRequestException>()
                    .Handle<TaskCanceledException>(),
                BackoffType = DelayBackoffType.Constant,
                UseJitter = true,
                MaxRetryAttempts = 3,
                Delay = TimeSpan.FromMilliseconds(500),
                OnRetry = args =>
                {
                    string message = $"OnRetry, Attempt: {args.AttemptNumber} Outcome: {args.Outcome}";
                    eCommerce.SharedLibrary.Logs.LogException.LogToConsole(message);
                    eCommerce.SharedLibrary.Logs.LogException.LogToDebugger(message);
                    return ValueTask.CompletedTask;
                }
            };

            // Retry strategy for ProductDTO
            var productRetryStrategy = new RetryStrategyOptions<ProductDTO>
            {
                ShouldHandle = new PredicateBuilder<ProductDTO>()
                    .Handle<HttpRequestException>()
                    .Handle<TaskCanceledException>(),
                BackoffType = DelayBackoffType.Constant,
                UseJitter = true,
                MaxRetryAttempts = 3,
                Delay = TimeSpan.FromMilliseconds(500),
                OnRetry = args =>
                {
                    string message = $"OnRetry, Attempt: {args.AttemptNumber} Outcome: {args.Outcome}";
                    eCommerce.SharedLibrary.Logs.LogException.LogToConsole(message);
                    eCommerce.SharedLibrary.Logs.LogException.LogToDebugger(message);
                    return ValueTask.CompletedTask;
                }
            };

            // Retry strategy for stock updates (bool)
            var stockRetryStrategy = new RetryStrategyOptions<bool>
            {
                ShouldHandle = new PredicateBuilder<bool>()
                    .Handle<HttpRequestException>()
                    .Handle<TaskCanceledException>(),
                BackoffType = DelayBackoffType.Constant,
                UseJitter = true,
                MaxRetryAttempts = 3,
                Delay = TimeSpan.FromMilliseconds(500),
                OnRetry = args =>
                {
                    string message = $"OnRetry, Attempt: {args.AttemptNumber} Outcome: {args.Outcome}";
                    eCommerce.SharedLibrary.Logs.LogException.LogToConsole(message);
                    eCommerce.SharedLibrary.Logs.LogException.LogToDebugger(message);
                    return ValueTask.CompletedTask;
                }
            };

            services.AddResiliencePipeline<string, CartDTO>("my-retry-pipeline-cart", builder =>
            {
                builder.AddRetry(cartRetryStrategy);
            });

            services.AddResiliencePipeline<string, ProductDTO>("my-retry-pipeline-product", builder =>
            {
                builder.AddRetry(productRetryStrategy);
            });

            services.AddResiliencePipeline<string, bool>("my-retry-pipeline-stock", builder =>
            {
                builder.AddRetry(stockRetryStrategy);
            });

            services.AddScoped<CheckoutService>();
            return services;
        }
    }
}