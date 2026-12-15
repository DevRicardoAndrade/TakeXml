using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using TakeXml.Application.Services.Processor;
using TakeXml.Application.Services.Upload;

namespace TakeXml.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<UploadService>();
            services.AddScoped<XmlProcessorService>();

            return services;
        }
    }
}
