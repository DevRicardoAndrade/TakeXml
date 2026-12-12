using RabbitMQ.Client;
using System.Runtime.CompilerServices;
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

        public async Task PublishAsync<T>(T message, CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);

            try
            {
                var channel = await _manager.FactoryChannel(cancellationToken);

                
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
