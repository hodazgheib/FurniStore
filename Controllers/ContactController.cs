using Microsoft.AspNetCore.Mvc;
using FurniStore.ViewModels;

namespace FurniStore.Controllers
{
    public class ContactController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(ContactViewModel model)
        {
            if (ModelState.IsValid)
            {
                ViewBag.Message = "Your message has been sent successfully.";
            }

            return View(model);
        }
    }
}