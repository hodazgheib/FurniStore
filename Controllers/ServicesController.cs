using Microsoft.AspNetCore.Mvc;

namespace FurniStore.Controllers
{
    public class ServicesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}