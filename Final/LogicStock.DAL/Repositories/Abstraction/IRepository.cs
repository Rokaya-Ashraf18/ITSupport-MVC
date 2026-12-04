using System;
using System.Collections.Generic;
using System.Text;

namespace LogicStock.DAL.Repositories.Abstraction
{
    public interface IRepository<T>
    {
        Task<T?> GetByIdAsync(int id);
        Task<IEnumerable<T>> GetAllAsync();
        Task AddAsync(T entity);
        Task Update(int id, T entity);
        Task DeleteAsync(int id);
        Task SaveAsync();
    }
}
