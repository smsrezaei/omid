using RabbitMQ.Client;
using RabbitMQHelper.Config;

namespace RabbitMQHelper.Contract;

public interface IQueuePool
{

    bool QueuePublish(VirtualHostType vHost, string qname, object header, object body, bool connectionPool = false);
    bool PublishToExchange(VirtualHostType vHost, string exchange, object header, object body);
    bool QueueSubscribe(VirtualHostType vHost, string qname, Action<string, string, IModel> messageReceiver);
    bool QueueSubscribe(IConnectionFactory connectionFactory, string qname, Action<string, string, IModel> messageReceiver);

}