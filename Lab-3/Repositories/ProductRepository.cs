using Lab_3.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_3.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly List<Product> _products = new();

        public async Task<Product> GetByIdAsync(int id)
        {
            return await Task.Run(() => _products.FirstOrDefault(p => p.Id == id));
        }

        public async Task<List<Product>> GetAllAsync()
        {
            return await Task.Run(() => _products.ToList());
        }

        public async Task AddAsync(Product product)
        {
            await Task.Run(() => _products.Add(product));
        }

        public async Task UpdateAsync(Product product)
        {
            await Task.Run(() =>
            {
                var existing = _products.FirstOrDefault(p => p.Id == product.Id);
                if (existing != null)
                {
                    existing.Name = product.Name;
                    existing.Quantity = product.Quantity;
                    existing.Price = product.Price;
                }
            });
        }

        public async Task DeleteAsync(int id)
        {
            await Task.Run(() =>
            {
                var product = _products.FirstOrDefault(p => p.Id == id);
                if (product != null)
                    _products.Remove(product);
            });
        }
    }
}
