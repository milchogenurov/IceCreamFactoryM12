using IceCreamFactoryM12.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

public class ProductController : Controller
{
    private readonly IProductService _productService;

    public ProductController(IProductService productService)
    {
        _productService = productService;
    }

    // GET: /Product
    public IActionResult Index()
    {
        // Uses GetAllAvailable()
        var products = _productService.GetAllAvailable();
        return View(products);
    }

    // GET: /Product/Details/5
    public IActionResult Details(int id)
    {
        var product = _productService.GetById(id);

        if (product == null)
            return NotFound();

        return View(product);
    }
}
