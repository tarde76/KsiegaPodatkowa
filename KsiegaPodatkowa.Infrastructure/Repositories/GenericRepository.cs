using KsiegaPodatkowa.Domain.Contracts;
using KsiegaPodatkowa.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KsiegaPodatkowa.Infrastructure.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly AppDbContext _dbContext;
        protected readonly DbSet<T> _dbSet;

        public GenericRepository(AppDbContext dBContext) 
        { 
            _dbContext = dBContext;
            _dbSet = _dbContext.Set<T>();
        }

        public async Task CommitAsync()
        {
            await _dbContext.SaveChangesAsync();
        }

        public async Task<T> CreateAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            await _dbContext.SaveChangesAsync();

            return entity;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await GetByIdAsync(id);

            if (entity == default)
            {
                return false;
            }

            _dbSet.Remove(entity);
            await _dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            if (id == default)
            {
                return false;
            }

            var entity = await GetByIdAsync(id);

            return entity != default;
        }

        public async Task<IQueryable<T>> GetAllAsNoTrackingAsync()
        {
            return await Task.FromResult(_dbSet.AsNoTracking());
        }

        public async Task<IQueryable<T>> GetAllAsync()
        {
            return await Task.FromResult(_dbSet.AsQueryable());
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            if(id == default)
            {
                return default;
            }

            return await _dbSet.FindAsync(id);
        }

        public async Task<bool> IsEmptyAsync()
        {
            var hasAnyData = await _dbSet.AnyAsync();

            return !hasAnyData;
        }

        public async Task UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
            await _dbContext.SaveChangesAsync();
        }

    }
}
