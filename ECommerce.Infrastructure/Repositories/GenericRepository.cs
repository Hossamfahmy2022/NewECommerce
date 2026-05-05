using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using ECommerce.Application.Interfaces;

namespace ECommerce.Infrastructure.Repositories
{
    public class GenericRepository<T> : IRepository<T> where T : class
    {
        private readonly DbContext _ctx;
        private readonly DbSet<T> _dbSet;
        public GenericRepository(DbContext ctx)
        {
            _ctx = ctx;
            _dbSet = ctx.Set<T>();
        }

        public IQueryable<T> Query() => _dbSet.AsQueryable();

        public async Task<T?> GetByIdAsync(Guid id) => await _dbSet.FindAsync(id).AsTask();

        public async Task AddAsync(T entity) => await _dbSet.AddAsync(entity);

        public void Update(T entity) => _dbSet.Update(entity);

        public void Remove(T entity) => _dbSet.Remove(entity);

        public async Task<List<T>> ListAsync(Expression<Func<T,bool>>? predicate = null)
        {
            if (predicate == null) return await _dbSet.ToListAsync();
            return await _dbSet.Where(predicate).ToListAsync();
        }
    }
}