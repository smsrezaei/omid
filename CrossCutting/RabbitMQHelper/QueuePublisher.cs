using Newtonsoft.Json;
using RabbitMQ.Client;
using System.IO.Compression;
using System.Text;

namespace RabbitMQHelper;

public class QueuePublisher
{
    private static readonly object padlock = new object();
    public static bool Publisher(IConnection connection, object header, object Body, string queueName)
    {
        lock (padlock)
        {
            using (var channel = connection.CreateModel())
            {
                    var properties = channel.CreateBasicProperties();
                    properties.Persistent = true;

                    properties.Headers = new Dictionary<string, object>();
                    properties.Headers.Add("0", JsonConvert.SerializeObject(header));

                    var messageBody = JsonConvert.SerializeObject(Body).Replace("\\", "");
                    byte[] messagebuffer = Encoding.UTF8.GetBytes(messageBody);
                    var queueExist = channel.QueueDeclarePassive(queueName);
                    channel.BasicPublish(string.Empty, queueName, properties, messagebuffer);
                    channel.Dispose();
            }
        }
        return true;
    }
    public static bool Publisher(IConnectionFactory connection, object header, object Body, string queueName)
    {
        lock (padlock)
        {
            using (var conn = connection.CreateConnection())
            using (var channel = conn.CreateModel())
            {
                    var properties = channel.CreateBasicProperties();
                    properties.Persistent = true;

                    properties.Headers = new Dictionary<string, object>();
                    properties.Headers.Add("0", JsonConvert.SerializeObject(header));

                    var messageBody = JsonConvert.SerializeObject(Body);
                    byte[] messagebuffer = Encoding.UTF8.GetBytes(messageBody);
                    var queueExist = channel.QueueDeclarePassive(queueName);
                    channel.BasicPublish(string.Empty, queueName, properties, messagebuffer);
                    channel.Dispose();
            }
        }
        return true;
    }

    public static bool Publisher(IModel channel, object header, object Body, string queueName)
    {
        lock (padlock)
        {
                var properties = channel.CreateBasicProperties();
                properties.Persistent = true;

                properties.Headers = new Dictionary<string, object>();
                properties.Headers.Add("0", JsonConvert.SerializeObject(header));

                var messageBody = JsonConvert.SerializeObject(Body);
                byte[] messagebuffer = Encoding.UTF8.GetBytes(messageBody);

                channel.BasicPublish(string.Empty, queueName, properties, messagebuffer);
                channel.Dispose();
        }
        return true;
    }

    public static bool PublishToExchange(IConnectionFactory connection, object header, object Body, string exchange, string routingKey = "*_Q")
    {
        lock (padlock)
        {
            using (var conn = connection.CreateConnection())
            using (var channel = conn.CreateModel())
            {
                    var properties = channel.CreateBasicProperties();
                    properties.Persistent = true;

                    properties.Headers = new Dictionary<string, object>();
                    properties.Headers.Add("0", JsonConvert.SerializeObject(header));

                    var messageBody = JsonConvert.SerializeObject(Body);
                    byte[] messagebuffer = Encoding.UTF8.GetBytes(messageBody);

                    channel.BasicPublish(exchange, routingKey, properties, messagebuffer);
                    channel.Dispose();
            }
        }
        return true;
    }

    private static byte[] Compress(byte[] input)
    {
        byte[] compressesData;

        using (var outputStream = new MemoryStream())
        {
            using (var zip = new GZipStream(outputStream, CompressionMode.Compress))
            {
                zip.Write(input, 0, input.Length);
            }

            compressesData = outputStream.ToArray();
        }

        return compressesData;
    }
}