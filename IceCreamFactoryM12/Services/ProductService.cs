using IceCreamFactoryM12.Data;
using IceCreamFactoryM12.Models;
using IceCreamFactoryM12.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace IceCreamFactoryM12.Services
{
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _context;

        public ProductService(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Product> GetAllAvailable()
        {
            return _context.Products
                .Include(p => p.Category)
                .Where(p => p.Quantity > 0)
                .OrderBy(p => p.Flavour)
                .ToList();
        }

        public Product GetById(int id)
        {
            var product = _context.Products
                .Include(p => p.Category)
                .FirstOrDefault(p => p.Id == id);

            if (product == null)
                throw new ArgumentException("Продуктът не съществува.");

            return product;
        }
    }
}
