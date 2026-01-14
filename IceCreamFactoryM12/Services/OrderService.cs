using IceCreamFactoryM12.Data;
using IceCreamFactoryM12.Models;
using IceCreamFactoryM12.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

public class OrderService : IOrderService
{
    private readonly ApplicationDbContext _context;

    public OrderService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<int> CreateOrderAsync(
        int clientId,
        List<(int productId, int quantity)> items)
    {
        if (!items.Any())
            throw new InvalidOperationException("Поръчката няма артикули.");

        var order = new Orders
        {
            ClientId = clientId,
            CreatedOn = DateTime.UtcNow,
            Status = "Създадена",
            TotalPrice = 0
        };

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        int totalPrice = 0;

        foreach (var item in items)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == item.productId);

            if (product == null)
                throw new InvalidOperationException("Продуктът не съществува.");

            if (product.Quantity < item.quantity)
                throw new InvalidOperationException("Недостатъчно количество.");

            var orderItem = new OrderItem
            {
                OrderId = order.Id,
                ProductId = product.Id,
                Quantity = item.quantity,
                UnitPrice = product.Price
            };

            totalPrice += (int)(item.quantity * product.Price);

            product.Quantity -= item.quantity;

            _context.OrderItems.Add(orderItem);
        }

        order.TotalPrice = totalPrice;

        await _context.SaveChangesAsync();

        return order.Id;
    }
    public async Task<List<Orders>> GetAllAsync()
    {
        return await _context.Orders
            .OrderByDescending(o => o.CreatedOn)
            .ToListAsync();
    }

    public async Task<Orders?> GetByIdAsync(int Id)
    {
        return _context.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .FirstOrDefault(o => o.Id == Id);
    }
    public Orders? GetByIdWithItems(int id)
    {
        return _context.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .FirstOrDefault(o => o.Id == id);
    }
}
