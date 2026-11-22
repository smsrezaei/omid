using EasyNetQ.Management.Client.Model;

namespace RabbitMQHelper.Contract;

public interface IManagementClient
{
    User GetUser(string userName);
    IEnumerable<EasyNetQ.Management.Client.Model.Queue> GetQueues();
    void DeleteQueue(string queueName, string vHost);
    void DeleteUser(User user);
}