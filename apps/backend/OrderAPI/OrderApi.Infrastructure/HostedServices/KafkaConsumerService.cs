using Confluent.Kafka;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using eCommerce.SharedLibrary.Events;
using OrderApi.Application.Interfaces;
using OrderApi.Domain.Entities;

namespace OrderApi.Infrastructure.HostedServices
{
    public class KafkaConsumerService : BackgroundService
    {
        private readonly IConsumer<Null, string> _consumer;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<KafkaConsumerService> _logger;
        private readonly string _topic;

        public KafkaConsumerService(IConfiguration configuration, IServiceScopeFactory scopeFactory, ILogger<KafkaConsumerService> logger)
        {
            _scopeFactory = scopeFactory ?? throw new ArgumentNullException(nameof(scopeFactory));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            var config = new ConsumerConfig
            {
                BootstrapServers = configuration["Kafka:BootstrapServers"] ?? throw new ArgumentNullException("Kafka:BootstrapServers not configured"),
                GroupId = configuration["Kafka:GroupId"] ?? throw new ArgumentNullException("Kafka:GroupId not configured"),
                AutoOffsetReset = AutoOffsetReset.Earliest,
                EnableAutoCommit = false,
                SocketTimeoutMs = 10000
            };
            _consumer = new ConsumerBuilder<Null, string>(config).Build();
            _topic = configuration["Kafka:Topic"] ?? throw new ArgumentNullException("Kafka topic not configured");
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("KafkaConsumerService subscribing to topic: {Topic}", _topic);
            try
            {
                _consumer.Subscribe(_topic);
                while (!stoppingToken.IsCancellationRequested)
                {
                    ConsumeResult<Null, string> result = null;
                    try
                    {
                        result = _consumer.Consume(TimeSpan.FromMilliseconds(100));
                        if (result == null)
                        {
                            await Task.Delay(100, stoppingToken);
                            continue;
                        }

                        _logger.LogInformation("Received message: {Message}", result.Message.Value);
                        var message = JsonSerializer.Deserialize<OrderCreatedEvent>(
                            result.Message.Value,
                            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                        if (message?.EventType == "OrderCreated")
                        {
                            _logger.LogInformation("Processing order: OrderId {OrderId}, UserId {UserId}", message.OrderId, message.UserId);
                            using var scope = _scopeFactory.CreateScope();
                            var orderRepository = scope.ServiceProvider.GetRequiredService<IOrder>();
                            var existingOrder = await orderRepository.FindByExternalOrderIdAsync(message.OrderId);
                            if (existingOrder == null)
                            {
                                var order = new Order
                                {
                                    ExternalOrderId = message.OrderId, // Set ExternalOrderId
                                    ClientId = message.UserId ?? 0,
                                    SessionId = message.SessionId,
                                    Email = message.Email,
                                    Subtotal = message.Subtotal,
                                    Tax = message.Tax,
                                    ShippingCost = message.ShippingCost,
                                    Total = message.Total,
                                    Status = message.Status,
                                    PaymentStatus = message.PaymentStatus,
                                    OrderedDate = message.CreatedAt,
                                    ShippingAddress = JsonSerializer.Serialize(message.ShippingAddress),
                                    Items = JsonSerializer.Serialize(message.Items)
                                };
                                var response = await orderRepository.CreateAsync(order);
                                if (!response.Flag)
                                {
                                    _logger.LogError("Failed to insert order: ExternalOrderId {OrderId}", message.OrderId);
                                }
                                else
                                {
                                    _logger.LogInformation("Order {OrderId} inserted successfully", message.OrderId);
                                }
                            }
                            else
                            {
                                _logger.LogWarning("Order {OrderId} already exists", message.OrderId);
                            }
                            _consumer.Commit(result);
                        }
                        else
                        {
                            _logger.LogWarning("Invalid or null message: {Message}", result.Message.Value);
                        }
                    }
                    catch (ConsumeException ex)
                    {
                        _logger.LogError(ex, "Kafka ConsumeException for topic {Topic}", _topic);
                        await Task.Delay(1000, stoppingToken);
                    }
                    catch (JsonException ex)
                    {
                        _logger.LogError(ex, "JSON deserialization error for message: {Message}", result?.Message.Value);
                        await Task.Delay(1000, stoppingToken);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error processing message for topic {Topic}: {Message}", _topic, result?.Message.Value);
                        await Task.Delay(1000, stoppingToken);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("KafkaConsumerService cancelled");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error subscribing to topic {Topic}", _topic);
            }
        }

        public override void Dispose()
        {
            _logger.LogInformation("Disposing KafkaConsumerService");
            _consumer.Close();
            _consumer.Dispose();
            base.Dispose();
        }
    }
}