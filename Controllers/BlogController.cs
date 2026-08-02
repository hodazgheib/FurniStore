using Microsoft.AspNetCore.Mvc;

namespace FurniStore.Controllers
{
    public class BlogController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}