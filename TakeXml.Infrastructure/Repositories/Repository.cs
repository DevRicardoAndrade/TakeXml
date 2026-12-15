using Microsoft.EntityFrameworkCore.Storage;
using TakeXml.Application.Interfaces.Repositories;
using TakeXml.Infrastructure.Data;

namespace TakeXml.Infrastructure.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly TakeXmlDbContext _context;
        private IDbContextTransaction? _transaction;

        public Repository(TakeXmlDbContext context)
        {
            _context = context;
        }

        public async Task AddManyAsync(IEnumerable<T> entities)
        {
            await _context.Set<T>().AddRangeAsync(entities);
            await _context.SaveChangesAsync();
        }
        public async Task BeginTransactionAsync()
        {
            if(_transaction is null)
                _transaction = await _context.Database.BeginTransactionAsync();
        }
        public async Task RollbackAsync()
        {
            if(_transaction is not null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public async Task CommitAsync()
        {
            if (_transaction is not null)
            {
                await _transaction.CommitAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public async Task UpdateManyAsync(IEnumerable<T> entities)
        {
            _context.Set<T>().UpdateRange(entities);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(T entity)
        {
            _context.Set<T>().Update(entity);
            await _context.SaveChangesAsync();
        }
    }
}
