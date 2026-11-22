using RabbitMQ.Client.Events;
using RabbitMQ.Client;
using System.Text;

namespace RabbitMQHelper;

public class QueueReceived
{
    public void Subscribe(IConnectionFactory connection, string queueName, Action<string, string, IModel> messageReceiver)
    {
        IModel channel = connection.CreateConnection().CreateModel();

        var consumer = new EventingBasicConsumer(channel);
        consumer.Received += (modelre, ea) =>
        {
            messageReceiver(
                arg1: Message(ea.Body),
                arg2: Header(ea.BasicProperties.Headers),
                arg3: channel);
        };

        channel.BasicConsume(queueName, true, consumer);

        string Message(ReadOnlyMemory<byte> body) => Encoding.UTF8.GetString(body.ToArray());

        string Header(IDictionary<string, object> headers)
        {
            if (headers != null)
            {
                var keys = headers.Keys;
                foreach (var item in keys)
                {
                    return Encoding.UTF8.GetString((byte[])headers[item]);
                }
            }
            return null;
        }
    }
}