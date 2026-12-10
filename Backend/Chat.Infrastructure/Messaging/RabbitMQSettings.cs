namespace Chat.Infrastructure.Messaging;

public class RabitMQSettings
{
    public string HostName{get;set;}=string.Empty;
    public int Port{get;set;}=5672;
    public string Username{get;set;}=string.Empty;
    public string Password{get;set;}=string.Empty;
    public string VirtualHost{get;set;}="/";
    public string ExchangeName{get;set;}=string.Empty;
    public string QueueName{get;set;}=string.Empty;
    public string RoutingKey{get;set;}=string.Empty;
}