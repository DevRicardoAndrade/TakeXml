using System;
using System.Collections.Generic;
using System.Text;

namespace TakeXml.Application.Interfaces.Queue
{
    public interface IMessagePublisher
    {
        Task PublishJsonAsync<T> (T message, CancellationToken cancellationToken = default);
    }
}
