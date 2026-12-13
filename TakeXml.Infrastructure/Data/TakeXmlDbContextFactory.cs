using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace TakeXml.Infrastructure.Data
{
    public class TakeXmlDbContextFactory : IDesignTimeDbContextFactory<TakeXmlDbContext>
    {
        public TakeXmlDbContext CreateDbContext(string[] args)
        {
            var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException("Connection string não encontrada.");
            }

            var optionsBuilder = new DbContextOptionsBuilder<TakeXmlDbContext>();

            optionsBuilder.UseSqlServer(connectionString);

            return new TakeXmlDbContext(optionsBuilder.Options);
        }
    }
}