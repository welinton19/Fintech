using Fintech.Domain.Events;
using Microsoft.Extensions.Hosting;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;


namespace Fintech.Infrastructure.Messaging.Consumer;

public class PaymentProcessedConsumer : BackgroundService
{
    private readonly IConnection _connection;
    private IChannel _channel;
    private const string QueueName = "payment.processed";

    public PaymentProcessedConsumer(IConnection connection)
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
            var evento = JsonSerializer.Deserialize<PaymentProcessedEvent>(json);

            await ProcessarAsync(evento);

            
            await _channel.BasicAckAsync(ea.DeliveryTag, multiple: false);
        };

        await _channel.BasicConsumeAsync(
            queue: QueueName,
            autoAck: false, 
            consumer: consumer);

       
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    private async Task ProcessarAsync(PaymentProcessedEvent evento)
    {
        
        Console.WriteLine($"Pagamento processado:Usuário {evento.UserId} " +
                          $"pagou {evento.FiatAmount} {evento.FiatCurrency} " +
                          $"usando {evento.CryptoAmount} BTC");

        await Task.CompletedTask;
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        await _channel?.CloseAsync();
        await base.StopAsync(cancellationToken);
    }
}
