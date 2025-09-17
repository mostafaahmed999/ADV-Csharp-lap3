using Lab_3.Models;
using Lab_3.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_3.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<Product> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<List<Product>> GetAllAsync()
        {
            var all = await _repository.GetAllAsync();
            return all.Where(p => p.Quantity > 0).ToList(); 
        }

        public async Task AddAsync(Product product)
        {
            if (product.Price <= 0)
                throw new ArgumentException("Product price must be greater than 0.");

            product.CreatedAt = DateTime.UtcNow;
            await _repository.AddAsync(product);
        }

        public async Task UpdateAsync(Product product)
        {
            await _repository.UpdateAsync(product);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}
