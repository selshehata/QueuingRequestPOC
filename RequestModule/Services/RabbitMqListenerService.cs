using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

public class RabbitMqListenerService : IHostedService
{
   
    private readonly string _queueName = "userRequests";

    public Task StartAsync(CancellationToken cancellationToken)
    {
        var factory = new ConnectionFactory() { HostName = "localhost", UserName = "guest", Password = "guest" };


        using (var connection =  factory.CreateConnection())
        using (var channel =  connection.CreateModel())
        {
             channel.QueueDeclare(queue: "userRequests",
                                  durable: false,
                                  exclusive: false,
                                  autoDelete: false,
                                  arguments: null);

            var consumer = new EventingBasicConsumer(channel);
            consumer.Received += async (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);
                Console.WriteLine(" [x] Received {0}", message);
            };
            channel.BasicConsume(queue: "userRequests",
                                 autoAck: true,
                                 consumer: consumer);
        }
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        //_channel?.Close();
        //_connection?.CloseAsync();
        return Task.CompletedTask;
    }

    //private void ProcessRequest(UserRequest request)
    //{
       
    //}
}