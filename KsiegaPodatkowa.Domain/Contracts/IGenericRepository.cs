using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KsiegaPodatkowa.Domain.Contracts
{
    public interface IGenericRepository<T> where T : class
    {
        Task<T> CreateAsync(T entity);
        Task UpdateAsync(T entity);
        Task<bool> DeleteAsync(int id);
        Task<IQueryable<T>> GetAllAsync();
        Task<IQueryable<T>> GetAllAsNoTrackingAsync();
        Task<T?> GetByIdAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<bool> IsEmptyAsync();
        Task CommitAsync();
    }
}
