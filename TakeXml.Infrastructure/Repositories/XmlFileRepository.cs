using Microsoft.EntityFrameworkCore;
using TakeXml.Application.Interfaces.Repositories;
using TakeXml.Domain.Entities;
using TakeXml.Domain.Enums;
using TakeXml.Infrastructure.Data;

namespace TakeXml.Infrastructure.Repositories
{
    internal class XmlFileRepository : Repository<XmlFile>, IXmlFileRepository
    {
        private readonly TakeXmlDbContext _context;
        public XmlFileRepository(TakeXmlDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<XmlFile>> FindByStatusAsync(Status status)
        {
            return await _context.XmlFiles.Where((x) => x.Status == status).OrderBy(x => x.CreatedAt).AsNoTracking().ToListAsync();
        }
    }
}
