using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using TakeXml.Application.UseCases.Processor;
using TakeXml.Application.UseCases.Upload;

namespace TakeXml.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<UploadFilesUseCase>();
            services.AddScoped<XmlProcessorUseCase>();

            return services;
        }
    }
}
