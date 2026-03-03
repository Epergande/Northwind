using Microsoft.AspNetCore.Mvc;
using System.Linq;

public class ProductController : Controller
{
    private readonly DataContext _context;

    public ProductController(DataContext context)
    {
        _context = context;
    }

    public IActionResult Category()
    {
        var categories = _context.Categories.ToList();
        return View(categories.OrderBy(c => c.CategoryName));
    }

  
    public IActionResult Products(int id)
    {
       
        var products = _context.Products.Where(p => p.CategoryId == id).OrderBy(p => p.ProductName).Where(p => !p.Discontinued).ToList();

        return View(products);
    }
   
}