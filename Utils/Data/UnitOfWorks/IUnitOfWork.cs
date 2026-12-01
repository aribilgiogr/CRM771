using Utils.Data.Repositories;
using Utils.Models;

namespace Utils.Data.UnitOfWorks
{
    public interface IUnitOfWork : IAsyncDisposable
    {
        IRepository<TEntity> GetRepository<TEntity>() where TEntity : class;
        Task<Reply> CommitAsync();
    }
}
