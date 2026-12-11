
using System.Text.Json;
using Chat.Application.Events;
using Chat.Infrastructure.Messaging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Chat.Worker;

public class Worker : BackgroundService
{
    private readonly IRabbitMQConnection _connection;
    private readonly RabitMQSettings _settings;
    private readonly ILogger<Worker> _logger;

    public Worker(
        IRabbitMQConnection connection,
        IOptions<RabitMQSettings> options,
        ILogger<Worker> logger)
    {
        _connection = connection;
        _settings = options.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        IChannel? channel = null;

        try
        {
            // Create RabbitMQ channel
            channel = await _connection.CreateChannelAsync(
                stoppingToken);

            // Declare exchange
            await channel.ExchangeDeclareAsync(
                exchange: _settings.ExchangeName,
                type: ExchangeType.Direct,
                durable: true,
                autoDelete: false,
                cancellationToken: stoppingToken);

            // Declare queue
            await channel.QueueDeclareAsync(
                queue: _settings.QueueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                cancellationToken: stoppingToken);

            // Bind queue to exchange
            await channel.QueueBindAsync(
                queue: _settings.QueueName,
                exchange: _settings.ExchangeName,
                routingKey: _settings.RoutingKey,
                cancellationToken: stoppingToken);

            // Process one message at a time
            await channel.BasicQosAsync(
                prefetchSize: 0,
                prefetchCount: 1,
                global: false,
                cancellationToken: stoppingToken);

            var consumer = new AsyncEventingBasicConsumer(channel);

            consumer.ReceivedAsync += async (_, eventArgs) =>
            {
                try
                {
                    // Convert RabbitMQ message into JSON object
                    var message = JsonSerializer.Deserialize<FileUploadedEvent>(
                        eventArgs.Body.Span);

                    if (message is null)
                    {
                        throw new JsonException(
                            "Received an empty or invalid FileUploadedEvent.");
                    }

                    // Process the event
                    await ProcessFileUploadedAsync(
                        message,
                        stoppingToken);

                    // Acknowledge successful processing
                    await channel.BasicAckAsync(
                        deliveryTag: eventArgs.DeliveryTag,
                        multiple: false,
                        cancellationToken: stoppingToken);

                    _logger.LogInformation(
                        "Message acknowledged. EventId: {EventId}",
                        message.EventId);
                }
                catch (JsonException ex)
                {
                    _logger.LogError(
                        ex,
                        "Invalid RabbitMQ message. Discarding message.");

                    // Invalid messages should not be requeued indefinitely
                    await channel.BasicNackAsync(
                        deliveryTag: eventArgs.DeliveryTag,
                        multiple: false,
                        requeue: false,
                        cancellationToken: stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Error processing RabbitMQ message.");

                    // Retry messages when processing fails
                    await channel.BasicNackAsync(
                        deliveryTag: eventArgs.DeliveryTag,
                        multiple: false,
                        requeue: true,
                        cancellationToken: stoppingToken);
                }
            };

            // Start consuming messages
            await channel.BasicConsumeAsync(
                queue: _settings.QueueName,
                autoAck: false,
                consumer: consumer,
                cancellationToken: stoppingToken);

            _logger.LogInformation(
                "RabbitMQ consumer started. Listening on queue: {QueueName}",
                _settings.QueueName);

            // Keep the Worker alive
            await Task.Delay(
                Timeout.Infinite,
                stoppingToken);
        }
        catch (OperationCanceledException)
            when (stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation(
                "RabbitMQ Worker is shutting down.");
        }
        catch (Exception ex)
        {
            _logger.LogCritical(
                ex,
                "RabbitMQ Worker encountered a fatal error.");
            
            throw;
        }
        finally
        {
            if (channel is not null)
            {
                await channel.DisposeAsync();
            }
        }
    }

    private Task ProcessFileUploadedAsync(
        FileUploadedEvent message,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            """
            Processing FileUploaded Event:
            EventId: {EventId}
            FileId: {FileId}
            FileName: {FileName}
            StorageKey: {StorageKey}
            UploadedBy: {UploadedBy}
            UploadedAt: {UploadedAt}
            """,
            message.EventId,
            message.FileId,
            message.FileName,
            message.StorageKey,
            message.UploadedBy,
            message.UploadedAt);

        return Task.CompletedTask;
    }
}
