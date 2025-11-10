using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApp3.Data;
using WpfApp3.Models;

namespace WpfApp3.Services
{
    public class PersonService : GenericService<Person>
    {
        public PersonService(AppDataContext dbContext) : base(dbContext)
        {
        }

        public async Task<Person?> GetAsync(int id) 
        {
            return await _dbSet.FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task<List<Person>> GetAllAsyncWithProductName()
        {
            return await _dbSet
                .Select(i => new Person 
                {
                    Id = i.Id,
                    Name = i.Name,
                    Age = i.Age,
                    Product = new Product 
                    {
                        Name = i.Product.Name
                    }
                })
            .ToListAsync();
        }
    }
}
