namespace Chat.Application.Interface;

public interface IMessagePublisher
{
    Task PublicAsync<T>(
        T message,
        string routingKey,
        CancellationToken cancellationToken=default
    );
}