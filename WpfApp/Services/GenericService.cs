using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApp3.Data;

namespace WpfApp3.Services
{
    public class GenericService<T> where T : class
    {
        protected AppDataContext _dataContext;
        protected DbSet<T> _dbSet;

        public GenericService(AppDataContext appDataContext)
        {
            _dataContext = appDataContext;
            _dbSet = _dataContext.Set<T>();
        }

        public virtual async Task<List<T>> GetAllAsync() 
        {
            return await _dbSet.ToListAsync();
        }

        public virtual async Task AddAsync(T entity) 
        {
            await _dbSet.AddAsync(entity);
            await _dataContext.SaveChangesAsync();
        }

        public virtual async Task UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
            await _dataContext.SaveChangesAsync();
        }

        public virtual async Task DeleteAsync(T entity) 
        {
            _dbSet.Remove(entity);
            await _dataContext.SaveChangesAsync();
        }
    }
}
