using Fintech.Domain.Events;
using Microsoft.Extensions.Hosting;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

namespace Fintech.Infrastructure.Messaging.Consumer;

public class PaymentFailedConsumer : BackgroundService
{
    private readonly IConnection _connection;
    private IChannel _channel;
    private const string QueueName = "payment.failed";

    public PaymentFailedConsumer(IConnection connection)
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
            var evento = JsonSerializer.Deserialize<PaymentFailedEvent>(json);

            await ProcessarAsync(evento);

            await _channel.BasicAckAsync(ea.DeliveryTag, multiple: false);
        };

        await _channel.BasicConsumeAsync(
            queue: QueueName,
            autoAck: false,
            consumer: consumer);

        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    private async Task ProcessarAsync(PaymentFailedEvent evento)
    {
        
        Console.WriteLine($"Pagamento falhou:Usuário {evento.UserId} " +
                          $"tentou pagar {evento.FiatAmount} {evento.FiatCurrency}. " +
                          $"Motivo: {evento.FailureReason}");

        await Task.CompletedTask;
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        await _channel?.CloseAsync();
        await base.StopAsync(cancellationToken);
    }
}
