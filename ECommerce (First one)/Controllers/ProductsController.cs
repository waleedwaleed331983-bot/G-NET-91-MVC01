using Microsoft.AspNetCore.Mvc;

namespace ECommerce__First_one_.Controllers
{
    public class ProductsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
