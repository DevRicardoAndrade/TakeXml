using Microsoft.Extensions.DependencyInjection;
using System.Text.Json;
using TakeXml.Application.Exceptions;
using TakeXml.Application.Interfaces.Repositories;
using TakeXml.Application.Interfaces.Storage;
using TakeXml.Domain.Entities;
using TakeXml.Domain.Enums;

namespace TakeXml.Application.UseCases.Processor
{
    public class XmlProcessorUseCase
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private IXmlFileRepository? _repository;
        public XmlProcessorUseCase(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }
        public async Task ExecuteAsync(string json)
        {
            
            try
            {
                
                using var scope = _scopeFactory.CreateScope();

                _repository = scope.ServiceProvider
                    .GetRequiredService<IXmlFileRepository>();

                if (_repository is null)
                    throw new Exception("Error while try get a repository.");

                var storage = scope.ServiceProvider.GetRequiredService<IFileStorage>();

                if (storage is null)
                    throw new Exception("Erro while try get a storage.");

                var xmlFile = JsonSerializer.Deserialize<XmlFile>(json);

                if(xmlFile is null)
                {
                    throw new JsonXmlFileConvertException("Failed to deserialize the JSON message.");
                }

                xmlFile.Status = Status.PROCESSING;


                await Task.Delay(5000);

                xmlFile.Status = Status.FINISHED;
                xmlFile.Path = storage.MoveXmlProcessed(xmlFile.Name, xmlFile.Path);
                xmlFile.UpdatedAt = DateTime.Now;
                await _repository.UpdateAsync(xmlFile);
            }
            catch(JsonXmlFileConvertException)
            {
                throw;
            }
            catch (ProcessXmlFileException ex)
            {
                ex.Item.Status = Status.ERROR;
                await _repository!.UpdateAsync(ex.Item);
                throw;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
