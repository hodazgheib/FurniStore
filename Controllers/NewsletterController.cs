using FurniStore.Data;
using FurniStore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FurniStore.Controllers
{
    public class NewsletterController : Controller
    {
        private readonly ApplicationDbContext _context;

        public NewsletterController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Subscribe(string name, string email)
        {
            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(email))
            {
                TempData["NewsletterMessage"] = "Please enter your name and email.";
                return Redirect(Request.Headers["Referer"].ToString() + "#newsletter");
            }

            bool exists = await _context.NewsletterSubscribers
                .AnyAsync(x => x.Email == email);

            if (exists)
            {
                TempData["NewsletterMessage"] = "This email is already subscribed.";
                return Redirect(Request.Headers["Referer"].ToString() + "#newsletter");
            }

            var subscriber = new NewsletterSubscriber
            {
                Name = name,
                Email = email
            };

            _context.NewsletterSubscribers.Add(subscriber);
            await _context.SaveChangesAsync();

            TempData["NewsletterMessage"] = "Thank you for subscribing!";

            return Redirect(Request.Headers["Referer"].ToString() + "#newsletter");
        }
    }
}