using Chat.Application.Interface;
using Chat.Infrastructure.Messaging;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Chat.Infrastructure;

public  static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.Configure<RabitMQSettings>(configuration.GetSection("RabbitMQSettings"));
        
        services.AddSingleton<IRabbitMQConnection,RabbitMQConnection>();
        services.AddSingleton<IMessagePublisher, MessagePublisher>();

        return services;
    }
}