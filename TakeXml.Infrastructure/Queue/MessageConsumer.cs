using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using TakeXml.Application.UseCases.Processor;

namespace TakeXml.Infrastructure.Queue
{
    public class MessageConsumer : BackgroundService
    {
        private readonly QueueManager _manager;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<MessageConsumer> _logger;
        private IChannel? _channel;

        public MessageConsumer(QueueManager manager, IServiceScopeFactory scopeFactory, ILogger<MessageConsumer> logger)
        {
            _manager = manager;
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected async override Task ExecuteAsync(CancellationToken cancellationToken)
        {
            if(_channel is not null)
            {
                await _manager.DisposeAsync();
                _channel = null;
            }
            _channel = await _manager.FactoryChannel(cancellationToken);

            if(_channel is null)
            {
                throw new Exception("Failed to create a channel.");
            }

            await _channel.BasicQosAsync(prefetchSize: 0, prefetchCount: 1, global: false, cancellationToken: cancellationToken);

            var consumer = new AsyncEventingBasicConsumer(_channel);

            consumer.ReceivedAsync += OnMessageReceived;

            await _channel.BasicConsumeAsync(
               queue: _manager.QueueName,
               autoAck: false,
               consumer: consumer,
               cancellationToken: cancellationToken);

            await Task.Delay(
                Timeout.Infinite,
                cancellationToken);
        }

        private async Task OnMessageReceived(object sender, BasicDeliverEventArgs eventArgs)
        {
            try
            {
                var body = eventArgs.Body.ToArray();

                var message = Encoding.UTF8.GetString(body);
                using var scope = _scopeFactory.CreateScope();

                var xmlProcessorService = scope.ServiceProvider
                    .GetRequiredService<XmlProcessorUseCase>();

                await xmlProcessorService.ExecuteAsync(message);

                await _channel!.BasicAckAsync(eventArgs.DeliveryTag, multiple: false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while consume queue: {Message}", ex.Message);
                await _channel!.BasicNackAsync(eventArgs.DeliveryTag, multiple: false, requeue: false);
            }

        }

        public async override void Dispose()
        {
            await _manager.DisposeAsync();
            _channel = null;
            base.Dispose();
        }
    }
}
