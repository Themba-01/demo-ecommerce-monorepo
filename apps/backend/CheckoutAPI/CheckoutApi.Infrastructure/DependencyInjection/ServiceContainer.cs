using Confluent.Kafka;
using eCommerce.SharedLibrary.DependencyInjection;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http; // Added for IHttpContextAccessor
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using CheckoutApi.Application.Interfaces;
using CheckoutApi.Infrastructure.Data;
using CheckoutApi.Infrastructure.Repositories;

namespace CheckoutApi.Infrastructure.DependencyInjection
{
    public static class ServiceContainer
    {
        public static IServiceCollection AddInfrastructureService(this IServiceCollection services, IConfiguration config)
        {
            SharedServiceContainer.AddSharedServices<CheckoutDbContext>(services, config, config["MySerilog:FileName"]!);
            services.AddScoped<ICheckout, CheckoutRepository>();
            services.AddHttpContextAccessor(); 
            services.AddSingleton<IProducer<Null, string>>(sp =>
            {
                var producerConfig = new ProducerConfig
                {
                    BootstrapServers = config["Kafka:BootstrapServers"],
                    Acks = Acks.Leader
                };
                return new ProducerBuilder<Null, string>(producerConfig).Build();
            });
            return services;
        }

        public static IApplicationBuilder UseInfrastructurePolicy(this IApplicationBuilder app)
        {
            SharedServiceContainer.UseSharedPolicies(app);
            return app;
        }
    }
}