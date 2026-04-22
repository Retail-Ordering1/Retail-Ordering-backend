using Microsoft.AspNetCore.Mvc;

namespace Retail_Ordering1.Controllers
{
    public class OrderController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
