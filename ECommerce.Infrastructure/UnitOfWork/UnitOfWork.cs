using Microsoft.EntityFrameworkCore.Storage;
using ECommerce.Infrastructure.Data;
using ECommerce.Application.Interfaces;
using ECommerce.Infrastructure.Repositories;

namespace ECommerce.Infrastructure.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork, IDisposable
    {
        private readonly ECommerceDbContext _ctx;
        public UnitOfWork(ECommerceDbContext ctx)
        {
            _ctx = ctx;
        }

        public IRepository<T> Repository<T>() where T : class => new GenericRepository<T>(_ctx);

        public async Task<int> SaveChangesAsync(CancellationToken ct = default) => await _ctx.SaveChangesAsync(ct);

        public async Task<IDbContextTransaction> BeginTransactionAsync() => await _ctx.Database.BeginTransactionAsync();

        public void Dispose() => _ctx.Dispose();
    }
}