using Microsoft.EntityFrameworkCore;
using TakeXml.Domain.Entities;

namespace TakeXml.Infrastructure.Data
{
    public class TakeXmlDbContext : DbContext
    {
        public TakeXmlDbContext(DbContextOptions<TakeXmlDbContext> options) : base(options)
        {
        }
        public DbSet<XmlFile> XmlFiles { get; set; }    
    }
}
