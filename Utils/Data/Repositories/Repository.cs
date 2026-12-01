using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Utils.Data.Repositories
{
    public class Repository<TEntity> : IRepository<TEntity> where TEntity : class
    {
        private readonly DbContext context;
        private readonly DbSet<TEntity> set;
        public Repository(DbContext context)
        {
            this.context = context;
            set = this.context.Set<TEntity>();
        }

        public async Task<bool> AllAsync(Expression<Func<TEntity, bool>> where, CancellationToken cancellationToken = default)
        {
            return await set.AllAsync(where ?? (_ => true), cancellationToken);
        }

        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>>? where = null, CancellationToken cancellationToken = default)
        {
            return await set.AnyAsync(where ?? (_ => true), cancellationToken);
        }

        public async Task<int> CountAsync(Expression<Func<TEntity, bool>>? where = null, CancellationToken cancellationToken = default)
        {
            return await set.CountAsync(where ?? (_ => true), cancellationToken);
        }

        public async Task CreateAsync(TEntity entity, CancellationToken cancellationToken = default)
        {
            await set.AddAsync(entity, cancellationToken);
        }

        public async Task CreateAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default)
        {
            await set.AddRangeAsync(entities, cancellationToken);
        }

        public void Delete(TEntity entity)
        {
            set.Remove(entity);
        }

        public void Delete(IEnumerable<TEntity> entities)
        {
            set.RemoveRange(entities);
        }

        public void Delete(Expression<Func<TEntity, bool>>? where = null)
        {
            var entities = where != null ? Query().Where(where) : Query();
            Delete(entities);
        }

        public IQueryable<TEntity> Query(bool enableTracking = false)
        {
            return set;
        }

        public void Update(TEntity entity)
        {
            set.Update(entity);
        }

        public void Update(IEnumerable<TEntity> entities)
        {
            set.UpdateRange(entities);
        }
    }
}
