using Microsoft.AspNetCore.Mvc;

namespace Northwind.Controllers
{
    public class HomeController(DataContext db) : Controller
    {
      
   
      private readonly DataContext _dataContext = db;

   public IActionResult Index() => View(_dataContext.Categories.OrderBy(c => c.CategoryName));
    
    }
}