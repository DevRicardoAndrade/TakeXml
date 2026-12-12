using RabbitMQ.Client;
using System;
using System.Collections.Generic;
using System.Runtime;
using System.Text;

namespace TakeXml.Infrastructure.Queue
{
    public class QueueManager
    {
        public string HostName { get; private set; }
        public int Port { get; private set; }
        public string UserName { get; private set; }
        public string Password { get; private set; }
        public string VirtualHost { get; private set; }
        public string QueueName { get; private set; }

        private IConnection? _connection;
        private IChannel? _channel;

        public QueueManager(string hostName, int port, string userName, string password, string virtualHost, string queueName)
        {
            HostName = hostName;
            Port = port;
            UserName = userName;
            Password = password;
            VirtualHost = virtualHost;
            QueueName = queueName;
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
                Password = Password,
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

            await _channel.QueueDeclareAsync(
               queue: QueueName,
               durable: true,
               exclusive: false,
               autoDelete: false,
               arguments: null,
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
    }
}
