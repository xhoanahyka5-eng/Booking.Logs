using System.Text.Json;
using Booking.Logs.Application.Abstractions.Persistence;
using Booking.Logs.Application.Contracts;
using Booking.Logs.Domain.Entities;
using Confluent.Kafka;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Booking.Logs.Infrastructure.Kafka;

public class KafkaBookingEventConsumerService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IConfiguration _configuration;
    private readonly ILogger<KafkaBookingEventConsumerService> _logger;

    public KafkaBookingEventConsumerService(
        IServiceScopeFactory scopeFactory,
        IConfiguration configuration,
        ILogger<KafkaBookingEventConsumerService> logger)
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
            GroupId = "booking-events-consumer-group",
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false,
            SecurityProtocol = SecurityProtocol.Plaintext
        };

        var topic = _configuration["Kafka:BookingEventsTopic"] ?? "booking.events";

        using var consumer = new ConsumerBuilder<Ignore, string>(config)
            .SetErrorHandler((_, e) =>
            {
                _logger.LogError("Kafka booking-event consumer error: {Reason}", e.Reason);
            })
            .Build();

        consumer.Subscribe(topic);
        _logger.LogInformation("Subscribed to booking events topic: {Topic}", topic);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var result = consumer.Consume(stoppingToken);

                if (result?.Message?.Value is null)
                    continue;

                var rawPayload = result.Message.Value;

                var eventMessage = JsonSerializer.Deserialize<BookingEventMessageDto>(
                    rawPayload,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (eventMessage is null)
                {
                    consumer.Commit(result);
                    continue;
                }

                using var scope = _scopeFactory.CreateScope();
                var repository = scope.ServiceProvider.GetRequiredService<IBookingEventRepository>();

                var exists = await repository.ExistsByEventIdAsync(eventMessage.EventId, stoppingToken);

                if (exists)
                {
                    consumer.Commit(result);
                    continue;
                }

                var entry = new BookingEventEntry
                {
                    EventId = eventMessage.EventId,
                    EventType = eventMessage.EventType,
                    BookingId = eventMessage.BookingId,
                    PropertyId = eventMessage.PropertyId,
                    GuestId = eventMessage.GuestId,
                    HostId = eventMessage.HostId,
                    Status = eventMessage.Status,
                    OccurredAtUtc = eventMessage.OccurredAtUtc,
                    ConsumedAtUtc = DateTime.UtcNow,
                    RawPayload = rawPayload
                };

                await repository.AddAsync(entry, stoppingToken);

                consumer.Commit(result);

                _logger.LogInformation(
                    "Booking event saved. EventType={EventType}, BookingId={BookingId}, Offset={Offset}",
                    entry.EventType,
                    entry.BookingId,
                    result.Offset);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (ConsumeException ex)
            {
                _logger.LogError(ex, "Kafka consume error for booking events");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected booking event consumer error");
            }
        }

        consumer.Close();
    }
}