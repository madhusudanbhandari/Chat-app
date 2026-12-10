using RabbitMQ.Client;

namespace Chat.Infrastructure.Messaging;

public interface IRabbitMQConnection
{
     Task<bool> IsConnectedAsync();
     Task<IChannel> CreateChannelAsync(CancellationToken cancellationToken=default);
     

}