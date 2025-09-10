using Domain;
using Domain.Contracts;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Presistance.Data.Repositories
{
    public class GenaricRepository<TEntity, TKey> : IGenaricRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        private readonly ApplicationDbContext _dbContext;

        public GenaricRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<TEntity>> GetAllAsync(bool withNoTracking = false)
        {
            if (withNoTracking)
                return await _dbContext.Set<TEntity>().ToListAsync();
            return await _dbContext.Set<TEntity>().AsNoTracking().ToListAsync();
        }

        public async Task<TEntity?> GetByIdAsync(TKey id) => await _dbContext.Set<TEntity>().FindAsync(id);
        public async Task AddAsync(TEntity entity) => await _dbContext.Set<TEntity>().AddAsync(entity);

        public void Update(TEntity entity) => _dbContext.Set<TEntity>().Update(entity);
        public void Delete(TEntity entity) => _dbContext.Set<TEntity>().Remove(entity);

        public async Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate)
        {
            return await _dbContext.Set<TEntity>().FirstOrDefaultAsync(predicate);
        }


        public async Task<TEntity?> GetByIdAsync(Specification<TEntity> specification)
        => await SpecificationEvaluator.GetQuery<TEntity>(_dbContext.Set<TEntity>(), specification).FirstOrDefaultAsync();

        public async Task<IEnumerable<TEntity?>> GetAllAsync(Specification<TEntity> specification)
        => await SpecificationEvaluator.GetQuery<TEntity>(_dbContext.Set<TEntity>(), specification).ToListAsync();

        public async Task<int> CountAsync(Specification<TEntity> specification)
        => await SpecificationEvaluator.GetQuery<TEntity>(_dbContext.Set<TEntity>(), specification).CountAsync();
    }
}
