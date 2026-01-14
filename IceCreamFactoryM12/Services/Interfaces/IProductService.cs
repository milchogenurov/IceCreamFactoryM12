using IceCreamFactoryM12.Models;

namespace IceCreamFactoryM12.Services.Interfaces
{
    public interface IProductService
    {
        IEnumerable<Product> GetAllAvailable();
        Product GetById(int id);
    }
}
