using System.Linq.Expressions;

namespace ECommerce.Application.Interfaces
{
    public interface IRepository<T> where T : class
    {
        IQueryable<T> Query();
        Task<T?> GetByIdAsync(Guid id);
        Task AddAsync(T entity);
        void Update(T entity);
        void Remove(T entity);
        Task<List<T>> ListAsync(Expression<Func<T,bool>>? predicate = null);
    }
}
