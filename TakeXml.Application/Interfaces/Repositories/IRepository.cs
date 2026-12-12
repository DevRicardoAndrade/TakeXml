
namespace TakeXml.Application.Interfaces.Repositories
{
    public interface IRepository<T>
    {
        Task AddManyAsync(IEnumerable<T> entities);
        Task BeginTransactionAsync();
        Task RollbackAsync();
        Task CommitAsync();
    }
}
