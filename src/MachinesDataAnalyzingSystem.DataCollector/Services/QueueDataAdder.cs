using MachinesDataAnalyzingSystem.DataCollector.ServiceContracts;
using RabbitMQ.Client;
using System.Text;

namespace MachinesDataAnalyzingSystem.DataCollector.Services;

public class QueueDataAdder : IQueueDataAdder
{
    private readonly IChannel? _channel;
    private readonly IConnection? _connection;
    private readonly ILogger<QueueDataAdder> _logger;


    public QueueDataAdder(IConfiguration configuration, ILogger<QueueDataAdder> logger)
    {
        _logger = logger;
        var connectionFactory = new ConnectionFactory
        {
            HostName = configuration.GetConnectionString("RabbitMQ"),
            Password = configuration["RabbitMQConnectionInfo:Password"],
            Port = int.Parse(configuration["RabbitMQConnectionInfo:Port"]),
            UserName = configuration["RabbitMQConnectionInfo:UserName"]
        };
        _connection = connectionFactory.CreateConnectionAsync().Result;
        _channel = _connection.CreateChannelAsync().Result;
        _channel.QueueDeclareAsync(configuration["RabbitMQConnectionInfo:QueueName"], true, false, false).Wait();
    }

    public async Task AddMessage(string message)
    {
        try
        {
            await _channel.BasicPublishAsync("", _channel.CurrentQueue, Encoding.UTF8.GetBytes(message));
            _logger.LogInformation($"Added data to queue at {DateTime.UtcNow.ToString("dd-MM-yyyy HH:mm:ss")}.");
        }
        catch(Exception e)
        {
            _logger.LogCritical($"Error has occured when adding machine data to queue: {e.Message}");
        }
    }
}