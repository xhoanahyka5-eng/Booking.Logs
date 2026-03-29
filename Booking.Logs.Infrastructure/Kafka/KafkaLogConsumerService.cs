using System.Text.Json;
using Booking.Logs.Application.Abstractions.Persistence;
using Booking.Logs.Application.Contracts;
using Booking.Logs.Domain.Entities;
using Confluent.Kafka;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;

namespace Booking.Logs.Infrastructure.Kafka;

public class KafkaLogConsumerService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IConfiguration _configuration;
    private readonly ILogger<KafkaLogConsumerService> _logger;

    public KafkaLogConsumerService(
        IServiceScopeFactory scopeFactory,
        IConfiguration configuration,
        ILogger<KafkaLogConsumerService> logger)
    {
        _scopeFactory = scopeFactory;
        _configuration = configuration;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var config = new ConsumerConfig
        {
            BootstrapServers = _configuration["Kafka:BootstrapServers"] ?? "localhost:9092",
            GroupId = "booking-logs-consumer-group",
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false,
            SecurityProtocol = SecurityProtocol.Plaintext
        };

        var topic = _configuration["Kafka:Topic"] ?? "booking.logs";

        using var consumer = new ConsumerBuilder<Ignore, string>(config)
            .SetErrorHandler((_, e) =>
            {
                _logger.LogError("Kafka consumer error: {Reason}", e.Reason);
            })
            .Build();

        consumer.Subscribe(topic);
        _logger.LogInformation("Subscribed to Kafka topic: {Topic}", topic);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var result = consumer.Consume(stoppingToken);

                if (result?.Message?.Value is null)
                    continue;

                var rawPayload = result.Message.Value;

                var logMessage = JsonSerializer.Deserialize<LogMessageDto>(
                    rawPayload,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                if (logMessage is null)
                {
                    consumer.Commit(result);
                    continue;
                }

                using var scope = _scopeFactory.CreateScope();
                var repository = scope.ServiceProvider.GetRequiredService<ILogEntryRepository>();

                var exists = await repository.ExistsByExternalIdAsync(logMessage.Id, stoppingToken);

                if (exists)
                {
                    consumer.Commit(result);
                    continue;
                }

                var entry = new LogEntry
                {
                    ExternalId = logMessage.Id,
                    Service = logMessage.Service,
                    Level = logMessage.Level,
                    Message = logMessage.Message,
                    Exception = logMessage.Exception,
                    UserId = logMessage.UserId,
                    TraceId = logMessage.TraceId,
                    CreatedAtUtc = logMessage.CreatedAtUtc,
                    ConsumedAtUtc = DateTime.UtcNow,
                    RawPayload = rawPayload
                };

                await repository.AddAsync(entry, stoppingToken);

                consumer.Commit(result);

                _logger.LogInformation(
                    "Saved log from Kafka. ExternalId={ExternalId}, Offset={Offset}",
                    entry.ExternalId,
                    result.Offset);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (ConsumeException ex)
            {
                _logger.LogError(ex, "Kafka consume error");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected consumer error");
            }
        }

        consumer.Close();
    }
}