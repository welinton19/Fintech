using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace Fintech.Infrastructure.Messaging;

public class RabbitMqPublisher : IAsyncDisposable
{
    private readonly IConnection _connection;
    private readonly IChannel _channel; 

    
    private RabbitMqPublisher(IConnection connection, IChannel channel)
    {
        _connection = connection;
        _channel = channel;
    }

    
    public static async Task<RabbitMqPublisher> CreateAsync(string hostname)
    {
        var factory = new ConnectionFactory { HostName = hostname };
        var connection = await factory.CreateConnectionAsync();
        var channel = await connection.CreateChannelAsync();
        return new RabbitMqPublisher(connection, channel);
    }

    public async Task PublishAsync<T>(string queueName, T message, string exchange = "")
    {
        await _channel.QueueDeclareAsync(
            queue: queueName,
            durable: true,       
            exclusive: false,
            autoDelete: false,
            arguments: null);

        var json = JsonSerializer.Serialize(message);
        var body = Encoding.UTF8.GetBytes(json);

        await _channel.BasicPublishAsync(
            exchange: exchange,
            routingKey: queueName,
            body: body);
    }

    public async ValueTask DisposeAsync()
    {
        if (_channel != null)
            await _channel.CloseAsync();

        if (_connection != null)
            await _connection.CloseAsync();
    }
}