using EasyNetQ.Management.Client;
using RabbitMQ.Client;

namespace RabbitMQHelper.Contract;

public interface IConnectionManagement
{
    IConnectionFactory GetConnection(string vHost);
    IConnection GetCnn(string vHost = "");
    EasyNetQ.Management.Client.IManagementClient GetManagementClientConnection();

}