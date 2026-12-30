namespace Kovan.Infrastructure.Messaging;

public sealed class RabbitMqOptions
{
    public string HostName { get; set; } = "127.0.0.1";
    public int Port { get; set; } = 5672;
    public string VirtualHost { get; set; } = "kovan";
    public string UserName { get; set; } = "kovan_app";
    public string Password { get; set; } = string.Empty;
}