using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Utils.Data.Repositories
{
    public interface IRepository<TEntity> where TEntity : class
    {
        // READ
        IQueryable<TEntity> Query(bool enableTracking = false);
        Task<bool> AnyAsync(Expression<Func<TEntity, bool>>? where = null, CancellationToken cancellationToken = default);
        Task<bool> AllAsync(Expression<Func<TEntity, bool>> where, CancellationToken cancellationToken = default);
        Task<int> CountAsync(Expression<Func<TEntity, bool>>? where = null, CancellationToken cancellationToken = default);

        // CREATE
        Task CreateAsync(TEntity entity, CancellationToken cancellationToken = default);
        Task CreateAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default);

        // UPDATE
        void Update(TEntity entity);
        void Update(IEnumerable<TEntity> entities);

        // DELETE
        void Delete(TEntity entity);
        void Delete(IEnumerable<TEntity> entities);
        void Delete(Expression<Func<TEntity, bool>>? where = null);
    }
}
