using Microsoft.AspNetCore.Mvc;

namespace Retail_Ordering1.Controllers
{
    public class CartController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
