using System.Text;
using System.Text.Json;
using RabbitMQ.Client;

namespace EInvoiceManagement.Business.RabbitMQ
{
    public class RabbitMqPublisher
    {
        private static RabbitMqPublisher _instance;
        public static RabbitMqPublisher Instance => _instance ??= new RabbitMqPublisher();

        public void Publish(string queueName, object message)
        {
            var factory = new ConnectionFactory() { HostName = "localhost" };
            using var connection = factory.CreateConnection();
            using var channel = connection.CreateModel();

            channel.QueueDeclare(queue: queueName, durable: true, exclusive: false, autoDelete: false, arguments: null);

            var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));

            channel.BasicPublish(exchange: "", routingKey: queueName, basicProperties: null, body: body);
        }
    }
}