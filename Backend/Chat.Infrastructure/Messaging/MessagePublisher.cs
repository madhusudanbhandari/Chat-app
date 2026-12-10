using System.Text.Json;
using System.Threading.Channels;
using Chat.Application.Interface;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace Chat.Infrastructure.Messaging;

public class MessagePublisher : IMessagePublisher
{
    private readonly IRabbitMQConnection _connection;
    private readonly RabitMQSettings _settings;

    public MessagePublisher(IRabbitMQConnection connection,IOptions<RabitMQSettings> options)
    {
        _connection=connection;
        _settings=options.Value;
    }

    public async Task PublicAsync<T>(T message, string routingKey,CancellationToken cancellationToken=default)
    {

        await using var channel= await _connection.CreateChannelAsync(cancellationToken);

        var body=JsonSerializer.SerializeToUtf8Bytes(message);

        var properties=new BasicProperties
        {
            ContentType="application/json",
            DeliveryMode=DeliveryModes.Persistent,
            MessageId=Guid.NewGuid().ToString(),
            Timestamp=new AmqpTimestamp(DateTimeOffset.UtcNow.ToUnixTimeSeconds())
        };

        await channel.BasicPublishAsync(
            exchange:_settings.ExchangeName,
            routingKey:routingKey,
            mandatory:true,
            basicProperties:properties,
            body:body,
            cancellationToken:cancellationToken
        );

    }


}