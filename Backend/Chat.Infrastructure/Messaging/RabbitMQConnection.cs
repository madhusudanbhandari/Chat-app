using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace Chat.Infrastructure.Messaging;

public class RabbitMQConnection : IRabbitMQConnection, IAsyncDisposable
{
    private readonly RabitMQSettings _settings;
    private  IConnection? _connection;
    private readonly SemaphoreSlim _semaphore=new (1,1);  //semaphoreSlim prevents multiple simaltaneous requests from creating multiple connections

    public RabbitMQConnection(IOptions<RabitMQSettings> options)
    {
        _settings=options.Value;
    }
    

    public async Task<IConnection> GetConnectionAsync()
    {
        if(_connection is {IsOpen:true})
            return _connection;

        await _semaphore.WaitAsync();

        try
        {
            if(_connection is {IsOpen:true})
                return _connection;
            
            var factory=new ConnectionFactory
            {
                HostName=_settings.HostName,
                Port=_settings.Port,
                UserName=_settings.Username,
                Password=_settings.Password,
                VirtualHost=_settings.VirtualHost
            };

            _connection=await factory.CreateConnectionAsync();

            return _connection;


        }
        finally
        {
            _semaphore.Release();
        }

    }

    public async Task<bool> IsConnectedAsync()
    {
        var connection=await GetConnectionAsync();
        return connection.IsOpen;
    }
    public async ValueTask DisposeAsync()
    {
        if(_connection is not null)
        {
            await _connection.DisposeAsync();

            _semaphore.Dispose();
        }

        
    }

    public async Task<IChannel> CreateChannelAsync(CancellationToken cancellationToken=default)
    {
        var connection= await GetConnectionAsync();

        var options=new CreateChannelOptions(
            publisherConfirmationsEnabled:true,
            publisherConfirmationTrackingEnabled:true
        );
        
        return await connection.CreateChannelAsync(options,cancellationToken);
    }





}