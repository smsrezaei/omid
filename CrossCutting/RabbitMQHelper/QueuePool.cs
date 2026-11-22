using RabbitMQ.Client;
using RabbitMQHelper.Config;
using RabbitMQHelper.Contract;
using System.Collections.Concurrent;

namespace RabbitMQHelper;

public class QueuePool : IQueuePool, IDisposable
{
    private QueuePool queueInstance;

    readonly IConnectionManagement _connectionManagement;
    private IConnection _connection;
    private ConcurrentDictionary<string, IConnection> _connectionPool;
    private string _vhost;
    public QueuePool(IConnectionManagement connectionManagement)
    {
        _connectionManagement = connectionManagement;
        _connectionPool= new ConcurrentDictionary<string, IConnection>();
    }


    public bool QueuePublish(VirtualHostType vHost, string qname, object header, object body, bool connectionPool = false)
    {
        _vhost = vHost.ToString();
        if (connectionPool)
        {
            _connectionPool.TryGetValue(_vhost, out _connection);
            if (_connection == null)
            {
                _connection = _connectionManagement.GetCnn(vHost.ToString().ToLower());
                _connectionPool.TryAdd(vHost.ToString(), _connection);
            }

            if (_connection != null && !_connection.IsOpen)
            {
                try { _connection.Close(); _connection.Dispose(); } catch (Exception ex) { }
                _connectionPool.Remove(vHost.ToString(), out var connection);
                _connection = _connectionManagement.GetCnn(vHost.ToString().ToLower());
                _connectionPool.TryAdd(vHost.ToString(), _connection);
            }
            return QueuePublisher.Publisher(_connection, header, body, qname);
        }
        else
        {
            var con = _connectionManagement.GetConnection(vHost.ToString().ToLower());
            return QueuePublisher.Publisher(con, header, body, qname);
        }

    }

    public bool PublishToExchange(VirtualHostType vHost, string exchange, object header, object body)
    {
        var con = _connectionManagement.GetConnection(vHost.ToString().ToLower());
        return QueuePublisher.PublishToExchange(con, header, body, exchange);

    }

    public bool QueueSubscribe(VirtualHostType vHost, string qname, Action<string, string, IModel> messageReceiver)
    {
        var con = _connectionManagement.GetConnection(vHost.ToString().ToLower());
        new QueueReceived().Subscribe(con, qname, messageReceiver);
        return true;
    }

    public bool QueueSubscribe(IConnectionFactory connectionFactory, string qname, Action<string, string, IModel> messageReceiver)
    {
        new QueueReceived().Subscribe(connectionFactory, qname, messageReceiver);
        return true;
    }

    public void Dispose()
    {
        if (_connection != null)
        {
            if (_connection.IsOpen)
            {
                _connection.Close();
            }
            _connection.Dispose();
        }
        foreach (var item in _connectionPool) {
            if(item.Value.IsOpen) item.Value.Close();
            item.Value.Dispose();
        }
    }

}

//if (_connection != null && _vhost != vHost.ToString())
//{
//    try { _connection.Close(); _connection.Dispose(); } catch (Exception ex) { }
//    _connection = _connectionManagement.GetCnn(vHost.ToString().ToLower());
//    _vhost = vHost.ToString();
//}