using Fintech.Domain.Events;
using Microsoft.Extensions.Hosting;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

namespace Fintech.Infrastructure.Messaging.Consumer;

public class CryptoConvertCosumer : BackgroundService
{
    private readonly IConnection _connection;
    private  IChannel _channel;
    private const string QueueName = "crypto.converted";

    public CryptoConvertCosumer(IConnection connection)
    {
        _connection = connection;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _channel = await _connection.CreateChannelAsync();
        await _channel.QueueDeclareAsync(
            queue: QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null);
        var consumer = new AsyncEventingBasicConsumer(_channel);
        consumer.ReceivedAsync += async (model, ea) =>
        {
            var body = ea.Body.ToArray();
            var json = Encoding.UTF8.GetString(body);
            var evento = JsonSerializer.Deserialize<CryptoConvertedEvent>(json);
            await ProcessarAsync(evento);
            await _channel.BasicAckAsync(ea.DeliveryTag, multiple: false);
        };
        await _channel.BasicConsumeAsync(
            queue: QueueName,
            autoAck: false,
            consumer: consumer);
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    private async Task ProcessarAsync(CryptoConvertedEvent evento)
    {
        Console.WriteLine($"Cripto convertida: Usuário {evento.UserId} " +
                          $"converteu {evento.Amount} {evento.FromCurrency} " +
                          $"para {evento.ConvertedAmount} {evento.ToCurrency} " +
                          $"com cotação de {evento.QuotePrice} no dia {evento.ConvertedAt}");
        await Task.CompletedTask;
    }

    public override void Dispose()
    {
        _channel?.CloseAsync();
        _connection?.CloseAsync();
        base.Dispose();
    }
}
