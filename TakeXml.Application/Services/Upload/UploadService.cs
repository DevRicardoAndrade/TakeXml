using Microsoft.AspNetCore.Http;
using TakeXml.Application.Interfaces.Repositories;
using TakeXml.Domain.Entities;
using TakeXml.Domain.Enums;

namespace TakeXml.Application.Services.Upload
{
    public class UploadService
    {
        private readonly IXmlFileRepository _repository;

        public UploadService(IXmlFileRepository repository)
        {
            _repository = repository;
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

                xmlFiles.Add(new XmlFile
                (
                    batchId,
                    newFileName,
                    xml.FileName,
                    path,
                    xml.Length
                ));
            }
            await _repository.BeginTransactionAsync();
            try
            {
                await _repository.AddManyAsync(xmlFiles);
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
