namespace RabbitMQHelper.Config;

public class ConnectionFactoryModel
{
    public string UserName { get; set; }
    public string Password { get; set; }
    public string HostName { get; set; }
    public string Port { get; set; }
    public string VirtualHost { get; set; }
    public bool AutomaticRecoveryEnabled { get; set; } = true;
    public int NetworkRecoveryInterval { get; set; } = 60;
    public int RequestedHeartbeat { get; set; } = 60;
}