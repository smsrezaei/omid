using EasyNetQ.Management.Client;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQHelper.Config;
using RabbitMQHelper.Contract;

namespace RabbitMQHelper;

public class ConnectionManagement : IConnectionManagement
{
    private EasyNetQ.Management.Client.IManagementClient managementClient; //easynetq
    private readonly ConnectionFactoryModel _connectionFactoryModel;
    private ConnectionFactory _connectionFactory;
    private IConnection _connection;
    public ConnectionManagement(IOptions<ConnectionFactoryModel> connectionFactoryoption)
    {
        _connectionFactoryModel = connectionFactoryoption.Value;
    }

    public IConnectionFactory GetConnection(string vHost)
    {
        //if (_connectionFactory!= null) return _connectionFactory;

        _connectionFactory = new ConnectionFactory()
        {
            UserName = _connectionFactoryModel.UserName,
            Password = _connectionFactoryModel.Password,
            HostName = _connectionFactoryModel.HostName,
            Endpoint = new AmqpTcpEndpoint(_connectionFactoryModel.HostName),
            VirtualHost = vHost, /*!string.IsNullOrWhiteSpace(vHost) ? vHost : _connectionFactoryModel.VirtualHost,*/
            AutomaticRecoveryEnabled = _connectionFactoryModel.AutomaticRecoveryEnabled,
            NetworkRecoveryInterval = TimeSpan.FromSeconds(_connectionFactoryModel.NetworkRecoveryInterval),
            RequestedHeartbeat = TimeSpan.FromSeconds(_connectionFactoryModel.RequestedHeartbeat)
        };
        return _connectionFactory;
    }
    public IConnection GetCnn(string vHost = "")
    {
        //if (_connection==null) return _connection = this.GetConnection(vHost).CreateConnection();
        //return _connection;
        return this.GetConnection(vHost).CreateConnection();
    }
    public EasyNetQ.Management.Client.IManagementClient GetManagementClientConnection()
    {
        if (managementClient == null)
        {
            managementClient = new EasyNetQ.Management.Client.ManagementClient(_connectionFactoryModel.HostName, _connectionFactoryModel.UserName, _connectionFactoryModel.Password);
        }

        return managementClient;
    }
}
