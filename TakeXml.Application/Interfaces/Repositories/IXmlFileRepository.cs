using System;
using System.Collections.Generic;
using System.Text;
using TakeXml.Domain.Entities;
using TakeXml.Domain.Enums;

namespace TakeXml.Application.Interfaces.Repositories
{
    public interface IXmlFileRepository : IRepository<XmlFile>
    {
        Task<List<XmlFile>> FindByStatusAsync(Status status);
    }
}
