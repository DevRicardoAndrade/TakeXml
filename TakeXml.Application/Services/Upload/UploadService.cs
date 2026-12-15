using Microsoft.AspNetCore.Http;
using TakeXml.Application.Interfaces.Queue;
using TakeXml.Application.Interfaces.Repositories;
using TakeXml.Domain.Entities;
using TakeXml.Domain.Enums;

namespace TakeXml.Application.Services.Upload
{
    public class UploadService
    {
        private readonly IXmlFileRepository _repository;
        private readonly IMessagePublisher _messagePublisher;

        public UploadService(IXmlFileRepository repository, IMessagePublisher messagePublisher)
        {
            _repository = repository;
            _messagePublisher = messagePublisher;
        }

        public async Task<List<XmlFile>> UploadAsync(List<IFormFile> xmls)
        {
            if(!Directory.Exists(XmlFolders.PendingFiles))
            {
                Directory.CreateDirectory(XmlFolders.PendingFiles);
            }
            var xmlFiles = new List<XmlFile>();
            var batchId = Guid.NewGuid();
            foreach (var xml in xmls)
            {

                var newFileName =  $"{Guid.NewGuid().ToString()}.xml";
                var path = Path.Combine(XmlFolders.PendingFiles, newFileName);
                var stream = new FileStream(path, FileMode.Create);
                await xml.CopyToAsync(stream);
                stream.Close();

                var xmlFile = new XmlFile
                (
                    0,
                    batchId,
                    newFileName,
                    xml.FileName,
                    path,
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
                if(xmlFiles.Any(x => x.Status == Status.ERROR))
                    await _repository.UpdateManyAsync(xmlFiles.Where(x => x.Status == Status.ERROR));

                await _repository.CommitAsync();
            }
            catch
            {
                await _repository.RollbackAsync();
                throw;
            }
            return xmlFiles;
        }
        public async Task<List<XmlFile>> ListPendingsAsync()
        {
            try
            {
                return await _repository.FindByStatusAsync(Status.PENDING);
            }
            catch
            {
                throw;
            }
        }
    }
}
