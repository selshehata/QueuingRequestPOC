// Controllers/RequestController.cs
using Microsoft.AspNetCore.Mvc;
using RabbitMQ.Client;
using ServiceA.Models;
using System.Text;
using System.Text.Json;

public class RequestController : Controller
{

  
    public IActionResult Index()
    {
        
        return View();
    }

    [HttpPost]
    public IActionResult Create(UserRequest request)
    {
        if (ModelState.IsValid)
        {
            SendMessageToQueue(request);
            return RedirectToAction("Success");
        }
        return View(request);
    }

    private async Task SendMessageToQueue(UserRequest request)
    {
        var factory = new ConnectionFactory() { HostName = "localhost" };
        using var connection = await factory.CreateConnectionAsync();
        using var channel = await connection.CreateChannelAsync();
        await channel.QueueDeclareAsync(queue: "userRequests", durable: false, exclusive: false, autoDelete: false, arguments: null);

        var message = JsonSerializer.Serialize(request);
        var body = Encoding.UTF8.GetBytes(message);
        var props = new BasicProperties();

        await channel.BasicPublishAsync(exchange: "", routingKey: "userRequests", mandatory: true, basicProperties: props, body: body);
    }
}