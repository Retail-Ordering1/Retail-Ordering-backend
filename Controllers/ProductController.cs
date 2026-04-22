using Microsoft.AspNetCore.Mvc;

namespace Retail_Ordering1.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
