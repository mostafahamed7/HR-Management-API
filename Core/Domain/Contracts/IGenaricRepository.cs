using Domain.Entities;
using System.Linq.Expressions;

namespace Domain.Contracts
{
    public interface IGenaricRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        Task<TEntity?> GetByIdAsync(TKey id);

        Task<IEnumerable<TEntity>> GetAllAsync(bool withNoTracking = false);

        Task AddAsync(TEntity entity);

        void Update(TEntity entity);

        void Delete(TEntity entity);

        public Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate);


        Task<TEntity?> GetByIdAsync(Specification<TEntity> specification);
        Task<IEnumerable<TEntity>> GetAllAsync(Specification<TEntity> specification);
        Task<int> CountAsync(Specification<TEntity> specification);

    }
}
