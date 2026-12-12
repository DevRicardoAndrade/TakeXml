using System;
using System.Collections.Generic;
using System.Text;
using TakeXml.Application.Interfaces.Repositories;
using TakeXml.Domain.Entities;
using TakeXml.Infrastructure.Data;

namespace TakeXml.Infrastructure.Repositories
{
    internal class XmlFileRepository : Repository<XmlFile>, IXmlFileRepository
    {
        public XmlFileRepository(TakeXmlDbContext context) : base(context)
        {
        }
    }
}
