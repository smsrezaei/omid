using EasyNetQ.Management.Client;
using EasyNetQ.Management.Client.Model;
//using RabbitMQHelper.Contract;

namespace RabbitMQHelper;

public class ManagementClient : Contract.IManagementClient
{

    readonly RabbitMQHelper.Contract.IConnectionManagement _connectionManagement;
    public ManagementClient(RabbitMQHelper.Contract.IConnectionManagement connectionManagement)
    {
        _connectionManagement = connectionManagement;
    }

    public IEnumerable<User> GetUsers()
    {
        return _connectionManagement.GetManagementClientConnection().GetUsers();
    }

    public void DeleteUser(User user)
    {
        _connectionManagement.GetManagementClientConnection().DeleteUser(user);
    }

    public User GetUser(string userName) => _connectionManagement.GetManagementClientConnection().GetUser(userName);
    public void CreateUser(UserInfo userInfo) => _connectionManagement.GetManagementClientConnection().CreateUser(userInfo);
    public void ChangeUserPassword(string userName, string newPassword) => _connectionManagement.GetManagementClientConnection().ChangeUserPassword(userName, newPassword);

    public void CreateExchange(ExchangeInfo exchangeInfo, Vhost vhost)
    {
        var exchange = new EasyNetQ.Management.Client.Model.Exchange(exchangeInfo.Name, vhost.Name, exchangeInfo.Type);
        _connectionManagement.GetManagementClientConnection().CreateExchange(exchangeInfo, vhost);
    }

    public Exchange GetExchange(string exchangeName, Vhost vhost) => _connectionManagement.GetManagementClientConnection().GetExchange(exchangeName, vhost);

    public IEnumerable<Exchange> GetExchanges() => _connectionManagement.GetManagementClientConnection().GetExchanges();

    public void DeleteExchange(Exchange exchange)
    {
        _connectionManagement.GetManagementClientConnection().DeleteExchange(exchange);
    }

    public void CreateVHost(string vHost) => _connectionManagement.GetManagementClientConnection().CreateVhost(vHost);
    public Vhost GetVhost(string vHostName) => _connectionManagement.GetManagementClientConnection().GetVhost(vHostName);
    public IEnumerable<Vhost> GetVhosts() => _connectionManagement.GetManagementClientConnection().GetVhosts();
    public void DeleteVirtualHost(Vhost vhost) => _connectionManagement.GetManagementClientConnection().DeleteVhost(vhost);
    public bool IsAlive(Vhost vhost) => _connectionManagement.GetManagementClientConnection().IsAlive(vhost);

    public void CreateQueue(EasyNetQ.Management.Client.Model.QueueInfo queueInfo, Vhost vhost, Exchange exchange = null, string routingKey = "*_Q")
    {

        _connectionManagement.GetManagementClientConnection().CreateQueue(queueInfo, vhost);

        if (exchange == null)
        {
            exchange = new EasyNetQ.Management.Client.Model.Exchange(exchange.Name, vhost.Name, exchange.Type);
        }
        var queue = this.GetQueue(queueInfo.Name, vhost);
        _connectionManagement.GetManagementClientConnection().CreateQueueBinding(exchange, queue, new BindingInfo(routingKey));

    }
    public EasyNetQ.Management.Client.Model.Queue GetQueue(string queueName, Vhost vhost) => _connectionManagement.GetManagementClientConnection().GetQueue(vhost, queueName );
    public IEnumerable<EasyNetQ.Management.Client.Model.Queue> GetQueues() => _connectionManagement.GetManagementClientConnection().GetQueues();
    public IEnumerable<Message> GetMessagesFromQueue(  EasyNetQ.Management.Client.Model.Queue queue, GetMessagesFromQueueInfo getMessagesfromQueueInfo) => _connectionManagement.GetManagementClientConnection().GetMessagesFromQueue(queue, getMessagesfromQueueInfo);
    public void DeleteQueue(string queueName, string vHost)
    {
        _connectionManagement.GetManagementClientConnection().DeleteQueue(this.GetQueue(queueName , this.GetVhost(vHost) ));
    }

    public Channel GetChannel(string channelName) => _connectionManagement.GetManagementClientConnection().GetChannel(channelName);
    public IEnumerable<Channel> GetChannels() => _connectionManagement.GetManagementClientConnection().GetChannels();

    public void CreatePermission(PermissionInfo permissionInfo, Vhost vhost) => _connectionManagement.GetManagementClientConnection().CreatePermission(vhost, permissionInfo );

    public void DeletePermission(Permission permission) => _connectionManagement.GetManagementClientConnection().DeletePermission(permission);

    public void DeletePolicy(string policyName, Vhost vhost) => _connectionManagement.GetManagementClientConnection().DeletePolicy(vhost, policyName );
    public void CreatePolicy(Policy policy) => _connectionManagement.GetManagementClientConnection().CreatePolicy(policy);
    public IEnumerable<Policy> GetPolicies() => _connectionManagement.GetManagementClientConnection().GetPolicies();

    public void CreateBinding(Exchange exchange, EasyNetQ.Management.Client.Model.Queue queue, BindingInfo bindingInfo) => _connectionManagement.GetManagementClientConnection().CreateQueueBinding(exchange, queue, bindingInfo);
    public void CreateBinding(Exchange sourceExchange, Exchange destinationExchange, BindingInfo bindingInfo) => _connectionManagement.GetManagementClientConnection().CreateExchangeBinding(sourceExchange, destinationExchange, bindingInfo);
    public void DeleteBinding(Binding binding) => _connectionManagement.GetManagementClientConnection().DeleteBinding(binding);
    public IEnumerable<Binding> GetBindings(Exchange fromExchange, Exchange toExchange) => _connectionManagement.GetManagementClientConnection().GetExchangeBindings(fromExchange, toExchange);
    public IEnumerable<Binding> GetBindings() => _connectionManagement.GetManagementClientConnection().GetBindings();
    public IEnumerable<Binding> GetBindings(Exchange exchange, EasyNetQ.Management.Client.Model.Queue queue) => _connectionManagement.GetManagementClientConnection().GetQueueBindings(exchange, queue);
    public IEnumerable<Binding> GetBindingsForQueue(EasyNetQ.Management.Client.Model.Queue queue) => _connectionManagement.GetManagementClientConnection().GetBindingsForQueue(queue);
    public IEnumerable<Binding> GetBindingsWithDestination(Exchange exchange) => _connectionManagement.GetManagementClientConnection().GetBindingsWithDestination(exchange);
    public IEnumerable<Binding> GetBindingsWithSource(Exchange exchange) => _connectionManagement.GetManagementClientConnection().GetBindingsWithSource(exchange);

    public void DisableTracing(Vhost vhost) => _connectionManagement.GetManagementClientConnection().DisableTracing(vhost);
    public void EnableTracing(Vhost vhost) => _connectionManagement.GetManagementClientConnection().EnableTracing(vhost);

    public IEnumerable<Connection> GetConnections() => _connectionManagement.GetManagementClientConnection().GetConnections();
    public void CloseConnection(Connection connection) => _connectionManagement.GetManagementClientConnection().CloseConnection(connection);

}
