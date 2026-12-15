using TakeXml.Application.Interfaces.Queue;
using TakeXml.Application.Interfaces.Repositories;
using TakeXml.Application.Interfaces.Storage;
using TakeXml.Application.Request;
using TakeXml.Domain.Entities;
using TakeXml.Domain.Enums;

namespace TakeXml.Application.UseCases.Upload
{
    public class UploadFilesUseCase
    {
        private readonly IXmlFileRepository _repository;
        private readonly IMessagePublisher _messagePublisher;
        private readonly IFileStorage _fileStorage;

        public UploadFilesUseCase(IXmlFileRepository repository, IMessagePublisher messagePublisher, IFileStorage fileStorage)
        {
            _repository = repository;
            _messagePublisher = messagePublisher;
            _fileStorage = fileStorage;
        }

        public async Task<List<XmlFile>> ExecuteAsync(List<UploadXmlRequest> xmls)
        {
            var xmlFiles = new List<XmlFile>();
            var batchId = Guid.NewGuid();
            foreach (var xml in xmls)
            { 
                var newFileName =  $"{Guid.NewGuid().ToString()}.xml";
                await _fileStorage.SaveXmlPendingAsync(xml.Content, newFileName);

                var xmlFile = new XmlFile
                (
                    0,
                    batchId,
                    newFileName,
                    xml.FileName,
                    Path.Combine(XmlFolders.PendingFiles, newFileName),
                    xml.Length
                );

                xmlFiles.Add(xmlFile);

            }
            await _repository.BeginTransactionAsync();
            try
            {
                await _repository.AddManyAsync(xmlFiles);
                foreach (var xmlFile in xmlFiles)
                {
                    try
                    {
                        await _messagePublisher.PublishJsonAsync(xmlFile);
                    }
                    catch
                    {
                        xmlFile.Status = Status.ERROR;
                        xmlFile.ErrorMessage = "Erro ao tentar enfileirar arquivos para processamento!";
                    }
                }

                var xmlFilesWithErros = xmlFiles.Where(x => x.Status == Status.ERROR).ToList();
                if (xmlFilesWithErros.Any())
                    await _repository.UpdateManyAsync(xmlFilesWithErros);

                await _repository.CommitAsync();
            }
            catch
            {
                await _repository.RollbackAsync();
                throw;
            }
            return xmlFiles;
        }
    }
}
