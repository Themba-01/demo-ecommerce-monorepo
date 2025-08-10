using eCommerce.SharedLibrary.Logs;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OrderApi.Application.Services;
using Polly;
using Polly.Retry;
using CheckoutApi.Application.DTOs;
using eCommerce.SharedLibrary.DTOs;
using OrderApi.Application.Interfaces;

namespace OrderApi.Application.DependencyInjection
{
    public static class OrderServiceContainer
    {
        public static IServiceCollection AddOrderApplicationService(this IServiceCollection services, IConfiguration config)
        {
            services.AddHttpClient<IOrderService, OrderService>(options =>
            {
                options.BaseAddress = new Uri(config["ApiGateway:BaseAddress"]!);
                options.Timeout = TimeSpan.FromSeconds(10);
            });

            // Retry strategy for ProductDTO
            var productRetryStrategy = new RetryStrategyOptions<ProductDTO>
            {
                ShouldHandle = new PredicateBuilder<ProductDTO>().Handle<HttpRequestException>().Handle<TaskCanceledException>(),
                BackoffType = DelayBackoffType.Constant,
                UseJitter = true,
                MaxRetryAttempts = 3,
                Delay = TimeSpan.FromMilliseconds(500),
                OnRetry = args =>
                {
                    string message = $"OnRetry, Attempt: {args.AttemptNumber} Outcome: {args.Outcome}";
                    LogException.LogToConsole(message);
                    LogException.LogToDebugger(message);
                    return ValueTask.CompletedTask;
                }
            };

            // Retry strategy for AppUserDTO
            var userRetryStrategy = new RetryStrategyOptions<AppUserDTO>
            {
                ShouldHandle = new PredicateBuilder<AppUserDTO>().Handle<HttpRequestException>().Handle<TaskCanceledException>(),
                BackoffType = DelayBackoffType.Constant,
                UseJitter = true,
                MaxRetryAttempts = 3,
                Delay = TimeSpan.FromMilliseconds(500),
                OnRetry = args =>
                {
                    string message = $"OnRetry, Attempt: {args.AttemptNumber} Outcome: {args.Outcome}";
                    LogException.LogToConsole(message);
                    LogException.LogToDebugger(message);
                    return ValueTask.CompletedTask;
                }
            };

            // Retry strategy for CheckoutDTO
            var checkoutRetryStrategy = new RetryStrategyOptions<CheckoutDTO>
            {
                ShouldHandle = new PredicateBuilder<CheckoutDTO>().Handle<HttpRequestException>().Handle<TaskCanceledException>(),
                BackoffType = DelayBackoffType.Constant,
                UseJitter = true,
                MaxRetryAttempts = 3,
                Delay = TimeSpan.FromMilliseconds(500),
                OnRetry = args =>
                {
                    string message = $"OnRetry, Attempt: {args.AttemptNumber} Outcome: {args.Outcome}";
                    LogException.LogToConsole(message);
                    LogException.LogToDebugger(message);
                    return ValueTask.CompletedTask;
                }
            };

            services.AddResiliencePipeline<string, ProductDTO>("my-retry-pipeline-product", builder =>
            {
                builder.AddRetry(productRetryStrategy);
            });

            services.AddResiliencePipeline<string, AppUserDTO>("my-retry-pipeline-user", builder =>
            {
                builder.AddRetry(userRetryStrategy);
            });

            services.AddResiliencePipeline<string, CheckoutDTO>("my-retry-pipeline-checkout", builder =>
            {
                builder.AddRetry(checkoutRetryStrategy);
            });

            services.AddScoped<IOrderService, OrderService>();
            //services.AddScoped<IOrder, OrderService>();
            return services;
        }
    }
}