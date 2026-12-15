using RabbitMQ.Client;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using TakeXml.Application.Interfaces.Queue;

namespace TakeXml.Infrastructure.Queue
{
    public sealed class MessagePublisher : IMessagePublisher
    {
        private readonly QueueManager _manager;
        private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

        public MessagePublisher(QueueManager manager)
        {
            _manager = manager;
        }

        public async Task PublishJsonAsync<T>(T message, CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);

            try
            {
                var channel = await _manager.FactoryChannel(cancellationToken);

                var json = JsonSerializer.Serialize(message);
                var body = Encoding.UTF8.GetBytes(json);

                var properties = new BasicProperties
                {
                    ContentType = "application/json",
                    DeliveryMode = DeliveryModes.Persistent
                };

                await channel.BasicPublishAsync(
                    exchange: QueueManager.XmlExchangeName,
                    routingKey: QueueManager.XmlRoutingKey,
                    mandatory: true,
                    basicProperties: properties,
                    body: body,
                    cancellationToken: cancellationToken);
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async ValueTask DisposeAsync()
        {
            await _semaphore.WaitAsync();
            await _manager.CloseAndClearAsync();
        }
    }
}
