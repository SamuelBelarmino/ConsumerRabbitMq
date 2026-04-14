using System.Text;
using Microsoft.AspNetCore.Mvc;
using RabbitMQ.Client;
using RabbitMQ.Client.Exceptions;

namespace ConsumerRabbitMq.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MessagesController : ControllerBase
{
    private readonly IConfiguration _configuration;

    public MessagesController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [HttpGet]
    public ActionResult<IEnumerable<string>> Get()
    {
        var hostName = _configuration["RabbitMq:HostName"] ?? "localhost";
        var port = int.TryParse(_configuration["RabbitMq:Port"], out var parsedPort) ? parsedPort : 5672;
        var userName = _configuration["RabbitMq:UserName"] ?? "guest";
        var password = _configuration["RabbitMq:Password"] ?? "guest";
        var virtualHost = _configuration["RabbitMq:VirtualHost"] ?? "/";
        var queueName = _configuration["RabbitMq:QueueName"] ?? "cliente.novo";
        var exchangeName = _configuration["RabbitMq:ExchangeName"] ?? "cliente.exchange";
        var routingKey = _configuration["RabbitMq:RoutingKey"] ?? "rk.cliente.novo";

        try
        {
            var factory = new ConnectionFactory
            {
                HostName = hostName,
                Port = port,
                UserName = userName,
                Password = password,
                VirtualHost = virtualHost
            };

            using var connection = factory.CreateConnection();
            using var channel = connection.CreateModel();

            channel.ExchangeDeclare(exchangeName, ExchangeType.Direct, durable: true, autoDelete: false);
            channel.QueueDeclare(queueName, durable: true, exclusive: false, autoDelete: false);
            channel.QueueBind(queueName, exchangeName, routingKey);

            var messages = new List<string>();

            while (true)
            {
                var result = channel.BasicGet(queueName, autoAck: false);
                if (result is null)
                {
                    break;
                }

                messages.Add(Encoding.UTF8.GetString(result.Body.ToArray()));
            }

            return Ok(messages);
        }
        catch (BrokerUnreachableException)
        {
            return StatusCode(503, "RabbitMQ indisponível. Verifique host/porta e se o container está ativo.");
        }
        catch (OperationInterruptedException ex)
        {
            return BadRequest($"Erro ao acessar fila/exchange: {ex.Message}");
        }
    }
}
