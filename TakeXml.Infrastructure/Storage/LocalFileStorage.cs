using TakeXml.Application;
using TakeXml.Application.Interfaces.Storage;

namespace TakeXml.Infrastructure.Storage
{
    public class LocalFileStorage : IFileStorage
    {
        public string MoveXmlProcessed(string fileName, string oldPath)
        {
            if (!Directory.Exists(XmlFolders.ProcessedFiles))
            {
                Directory.CreateDirectory(XmlFolders.ProcessedFiles);
            }
            var newFilePath = Path.Combine(XmlFolders.ProcessedFiles, fileName);

            File.Move(oldPath, newFilePath);

            return newFilePath;

        }
        public async Task<string> SaveXmlPendingAsync(Stream content, string fileName)
        {
            if (!Directory.Exists(XmlFolders.PendingFiles))
            {
                Directory.CreateDirectory(XmlFolders.PendingFiles);
            }

            var path = Path.Combine(XmlFolders.PendingFiles, fileName);

            await using var stream = new FileStream(path, FileMode.Create, FileAccess.Write);

            await content.CopyToAsync(stream);

            return path;
        }
    }
}
