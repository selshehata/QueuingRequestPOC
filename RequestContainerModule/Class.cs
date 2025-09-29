// Services/RabbitMqListenerService.cs
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

public class RabbitMqListenerService : IHostedService
{

    private readonly string _queueName = "userRequests";

    public  Task StartAsync(CancellationToken cancellationToken)
    {
        var factory = new ConnectionFactory() { HostName = "localhost", UserName = "guest", Password = "guest" };


        using (var connection = await factory.CreateConnectionAsync())
        using (var channel = await connection.CreateChannelAsync())
        {
            await channel.QueueDeclareAsync(queue: "userRequests",
                                  durable: false,
                                  exclusive: false,
                                  autoDelete: false,
                                  arguments: null);

            var consumer = new AsyncEventingBasicConsumer(channel);
            consumer.ReceivedAsync += async (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);
                Console.WriteLine(" [x] Received {0}", message);
            };
            await channel.BasicConsumeAsync(queue: "userRequests",
                                 autoAck: true,
                                 consumer: consumer);
        }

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