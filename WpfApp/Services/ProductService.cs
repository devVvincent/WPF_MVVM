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
    public class ProductService : GenericService<Product>
    {
        public ProductService(AppDataContext appDataContext) : base(appDataContext) { }
        
        public async Task<Product?> GetProduct(int id) 
        {
            return await _dbSet.FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}
