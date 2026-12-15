using System;
using System.Collections.Generic;
using System.Text;

namespace TakeXml.Application.Interfaces.Storage
{
    public interface IFileStorage
    {
        Task<string> SaveXmlPendingAsync(Stream content, string fileName);
        string MoveXmlProcessed(string fileName, string oldPath);
    }
}
