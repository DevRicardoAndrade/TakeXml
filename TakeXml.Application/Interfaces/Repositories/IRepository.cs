
namespace TakeXml.Application.Interfaces.Repositories
{
    public interface IRepository<T>
    {
        Task AddManyAsync(IEnumerable<T> entities);
        Task UpdateManyAsync(IEnumerable<T> entities);
        Task UpdateAsync(T entity);
        Task BeginTransactionAsync();
        Task RollbackAsync();
        Task CommitAsync();
    }
}
