using IceCreamFactoryM12.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

public class OrderController : Controller
{
    private readonly IOrderService _orderService;

    public OrderController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    // GET: /Order
    public async Task<IActionResult> Index()
    {
        var orders = await _orderService.GetAllAsync();
        return View(orders);
    }

    // GET: /Order/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var order = await _orderService.GetByIdAsync(id);

        if (order == null)
            return NotFound();

        return View(order);
    }

    // POST: /Order/Create
    [HttpPost]
    public async Task<IActionResult> Create(
        int clientId,
        List<int> productIds,
        List<int> quantities)
    {
        if (productIds.Count != quantities.Count)
            return BadRequest();

        var items = new List<(int productId, int quantity)>();

        for (int i = 0; i < productIds.Count; i++)
        {
            items.Add((productIds[i], quantities[i]));
        }

        var orderId = await _orderService.CreateOrderAsync(clientId, items);

        return RedirectToAction(nameof(Details), new { id = orderId });
    }
}
