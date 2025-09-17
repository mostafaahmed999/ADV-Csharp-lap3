using Lab_3.Models;
using Lab_3.Repositories;
using Lab_3.Services;

namespace Lab_3
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            IProductRepository repo = new ProductRepository();
            IProductService service = new ProductService(repo);

            var product = new Product
            {
                Id = 1,
                Name = "Laptop",
                Quantity = 10,
                Price = 1200
            };

            await service.AddAsync(product);

            Console.WriteLine("All Products:");
            var products = await service.GetAllAsync();
            foreach (var p in products)
            {
                Console.WriteLine($"{p.Id} - {p.Name} - ${p.Price} - Qty: {p.Quantity}");
            }

            try
            {
                await service.AddAsync(new Product
                {
                    Id = 2,
                    Name = "Invalid Product",
                    Quantity = 1,
                    Price = 0
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
