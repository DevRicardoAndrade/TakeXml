using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using TakeXml.Application.Exceptions;
using TakeXml.Application.Interfaces.Repositories;
using TakeXml.Domain.Entities;
using TakeXml.Domain.Enums;

namespace TakeXml.Application.Services.Processor
{
    public class XmlProcessorService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private IXmlFileRepository? _repository;
        public XmlProcessorService(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }
        private string MoveProcessedFile(string fileName, string oldFilePath)
        {
            if (!Directory.Exists(XmlFolders.ProcessedFiles))
            {
                Directory.CreateDirectory(XmlFolders.ProcessedFiles);
            }
            var newFilePath = Path.Combine(XmlFolders.ProcessedFiles, fileName);

            File.Move(oldFilePath, newFilePath);

            return newFilePath;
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

                var xmlFile = JsonSerializer.Deserialize<XmlFile>(json);

                if(xmlFile is null)
                {
                    throw new JsonXmlFileConvertException("Failed to deserialize the JSON message.");
                }

                xmlFile.Status = Status.PROCESSING;


                await Task.Delay(5000);

                xmlFile.Status = Status.FINISHED;
                xmlFile.Path = MoveProcessedFile(xmlFile.Name, xmlFile.Path);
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
