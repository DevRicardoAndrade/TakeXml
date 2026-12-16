using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using TakeXml.Application.Interfaces.Queue;
using TakeXml.Infrastructure.Queue;
using TakeXml.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using TakeXml.Application.Interfaces.Repositories;
using TakeXml.Infrastructure.Repositories;
using TakeXml.Application.Interfaces.Storage;
using TakeXml.Infrastructure.Storage;

namespace TakeXml.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration, bool enableHostedServices = true)
        {
            services.AddDbContext<TakeXmlDbContext>(options => options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            services.Configure<RabbitMQSettings>(configuration.GetSection("RabbitMQ"));

            services.AddSingleton<QueueManager>();

            services.AddScoped<IMessagePublisher, MessagePublisher>();
            services.AddScoped<IFileStorage, LocalFileStorage>();
            services.AddScoped<IXmlFileRepository, XmlFileRepository>();
            if (enableHostedServices)
            {
                services.AddHostedService<MessageConsumer>();
            }

            return services;
        }
    }
}
