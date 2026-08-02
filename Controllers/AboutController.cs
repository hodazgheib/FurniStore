using Microsoft.AspNetCore.Mvc;

namespace FurniStore.Controllers
{
    public class AboutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}