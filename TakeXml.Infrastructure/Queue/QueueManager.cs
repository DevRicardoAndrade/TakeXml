using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace TakeXml.Infrastructure.Queue
{
    public class QueueManager
    {
        public const string XmlExchangeName = "takexml.exchange";
        public const string XmlRoutingKey = "takexml.routingKey";
        public string HostName { get; }
        public int Port { get; }
        public string UserName { get; }
        private string _password;
        public string VirtualHost { get; }
        public string QueueName { get; }
        private IConnection? _connection;
        private IChannel? _channel;

        public QueueManager(IOptions<RabbitMQSettings> options)
        {
            var settings = options.Value;

            HostName = settings.Host;
            Port = settings.Port;
            UserName = settings.UserName;
            _password = settings.Password;
            VirtualHost = settings.VirtualHost;
            QueueName = settings.QueueName;
        }


        private async Task<IConnection> FactoryConnection(CancellationToken cancellationToken)
        {
            if (_connection is not null && _connection.IsOpen)
                return _connection;

            var factory = new ConnectionFactory()
            {
                HostName = HostName,
                Port = Port,
                UserName = UserName,
                Password = _password,
                VirtualHost = VirtualHost,
                AutomaticRecoveryEnabled = true
            };

            _connection = await factory.CreateConnectionAsync(cancellationToken);

            _channel = null;

            return _connection;
        }

        public async Task<IChannel> FactoryChannel(CancellationToken cancellationToken)
        {
            if (_channel is not null && _channel.IsOpen)
                return _channel;

            var connection = await FactoryConnection(cancellationToken);

            _channel = await connection.CreateChannelAsync();

            await _channel.ExchangeDeclareAsync(
                exchange: XmlExchangeName,
                type: ExchangeType.Direct,
                durable: true,
                autoDelete: false,
                cancellationToken: cancellationToken
            );

            await _channel.QueueDeclareAsync(
                queue: QueueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null,
                cancellationToken: cancellationToken
            );
            await _channel.QueueBindAsync(
                queue: QueueName,
                exchange: XmlExchangeName,
                routingKey: XmlRoutingKey,
                cancellationToken: cancellationToken
            );
            return _channel;
        }

       public async Task CloseAndClearAsync()
        {
            if (_channel is not null && _channel.IsOpen)
            {
                await _channel.CloseAsync();
                await _channel.DisposeAsync();
                _channel = null;
            }
            if (_connection is not null && _connection.IsOpen)
            {
                await _connection.CloseAsync();
                await _connection.DisposeAsync();
                _connection = null;
            }
        }
        public void Dipose()
        {
            if (_channel is not null)
                _channel.Dispose();
            if (_connection is not null)
                _connection.Dispose();
        }
    }
}
