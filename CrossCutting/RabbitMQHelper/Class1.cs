using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using RabbitMQ.Client.Events;
using RabbitMQ.Client;
using RabbitMQHelper.Config;
using RabbitMQHelper.Contract;
using System.Text;

namespace RabbitMQHelper;

public class Class1
{
}
//https://www.rabbitmq.com/tutorials/tutorial-two-dotnet.html
//https://stackoverflow.com/questions/37307437/rabbitmq-manual-ack-on-c-sharp-client
//https://medium.com/@giorgos.dyrrahitis/net-core-and-rabbitmq-5f3c76f39de6
//https://stackoverflow.com/questions/28604332/rabbitmq-ack-or-nack-leaving-messages-on-the-queue
//https://www.rabbitmq.com/dotnet-api-guide.html#custom-task-scheduler

/*

namespace Ico.Algo.IcoRLC
{
    public interface IRLCReader
    {
        public void InitRlc();
    }
    public class RLCReader : IRLCReader
    {

        private RLCReader _instance;

        private readonly IQueuePool _queueClient;

        private static readonly object InstantiationLock = new object();

        private readonly System.IServiceProvider _serviceProvider;

        private readonly IOptions<ConnectionFactoryModel> _connectionFactoryModel;

        private IModel rabbitChannel = null;

        public RLCReader(
            IServiceProvider serviceProvider
            , IQueuePool queueClient
            , IOptions<ConnectionFactoryModel> connectionFactoryModel
            )
        {
            _serviceProvider = serviceProvider;
            _queueClient = queueClient;
            _connectionFactoryModel = connectionFactoryModel;
        }

        public void InitRlc()
        {
            //_queueClient.QueueSubscribe(VirtualHostType.icocommand, QueueName, MessageReceiver);
            ConnectionFactory rabbitFactory = new ConnectionFactory()
            {
                HostName = _connectionFactoryModel.Value.HostName,
                Port = 5672,
                UserName = _connectionFactoryModel.Value.UserName,
                Password = _connectionFactoryModel.Value.Password,
                VirtualHost = _connectionFactoryModel.Value.VirtualHost, //"icocommand", //_connectionFactoryModel.Value.VirtualHost,
            };
            var rabbitConnection = rabbitFactory.CreateConnection();
            rabbitChannel = rabbitConnection.CreateModel();
            rabbitChannel.QueueDeclare(queue: _connectionFactoryModel.Value.Queue, durable: true, exclusive: false, autoDelete: false, arguments: null);
            rabbitChannel.BasicQos(0, 100, true);
            var rlcConsumer = new EventingBasicConsumer(rabbitChannel);
            rlcConsumer.Received += RlcConsumer_Received;
            rabbitChannel.BasicConsume(queue: _connectionFactoryModel.Value.Queue,
                             autoAck: false,
                             consumer: rlcConsumer);
        }


        private void RlcConsumer_Received(object? sender, BasicDeliverEventArgs ea)
        {
            var messageByte = ea.Body.ToArray();
            var body = Encoding.UTF8.GetString(messageByte);

            try
            {
                var rLCMessage = JsonConvert.DeserializeObject<RLCMessage>(body);

            }
            catch (Exception ex)
            {
                Console.WriteLine("body-->>  {0}", body);
                Console.WriteLine("error-->>  {0}", ex.Message);
            }
            finally
            {
                rabbitChannel.BasicAck(deliveryTag: ea.DeliveryTag, multiple: false);
            }
        }


    }
    public static class Extention
    {
        public static DateTime? ToDateTime(this string dateTimeValue)
        {
            var dateValue = dateTimeValue.Substring(0, 8).ConvertToIntTryParse() ?? 0;
            var timeValue = dateTimeValue.Substring(0, 6).ConvertToIntTryParse() ?? 0;
            if (dateValue > 99991231 || dateValue < 00010101)
                return null;
            if (timeValue > 235959 || timeValue < 000000)
                return null;

            var dEven = dateValue.ToString("D8") + timeValue.ToString("D6");
            int year = dEven.Substring(0, 4).ConvertToIntTryParse() ?? 1;
            int month = dEven.Substring(4, 2).ConvertToIntTryParse() ?? 1;
            int day = dEven.Substring(6, 2).ConvertToIntTryParse() ?? 1;
            int hour = dEven.Substring(8, 2).ConvertToIntTryParse() ?? 0;
            int minute = dEven.Substring(10, 2).ConvertToIntTryParse() ?? 0;
            int second = dEven.Substring(12, 2).ConvertToIntTryParse() ?? 0;

            var dateTime = new DateTime(year, month, day, hour, minute, second);
            return dateTime;
        }

        public static int? ConvertToIntTryParse(this string stringValue)
        {
            int? intValue = null;
            try
            {
                if (string.IsNullOrEmpty(stringValue))
                    intValue = null;
                else
                {
                    stringValue = stringValue.Trim();
                    var canConvert = int.TryParse(stringValue, out var refIntValue);
                    if (!canConvert)
                        intValue = null;
                    else
                        intValue = refIntValue;
                }
            }
            catch (Exception e)
            {
            }
            return intValue;
        }

        public static DateTime? ToDate(this string dateStr)
        {
            var dateValue = dateStr.Substring(0, 8).ConvertToIntTryParse() ?? 0;
            if (dateValue > 99991231 || dateValue < 00010101)
                return null;

            var dEven = dateValue.ToString("D8");
            int year = dEven.Substring(0, 4).ConvertToIntTryParse() ?? 1;
            int month = dEven.Substring(4, 2).ConvertToIntTryParse() ?? 1;
            int day = dEven.Substring(6, 2).ConvertToIntTryParse() ?? 1;

            var dateTime = new DateTime(year, month, day);
            return dateTime;
        }

    }
}
*/