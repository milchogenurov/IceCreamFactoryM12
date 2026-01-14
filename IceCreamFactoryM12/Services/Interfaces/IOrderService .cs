using IceCreamFactoryM12.DTOs;
using IceCreamFactoryM12.Models;

namespace IceCreamFactoryM12.Services.Interfaces
{
    public interface IOrderService
    {
        Task<int> CreateOrderAsync(int clientId, List<(int productId, int quantity)> items);
        Task<List<Orders>> GetAllAsync();
        Task<Orders?> GetByIdAsync(int orderId);
        Orders? GetByIdWithItems(int id);

    }
}
