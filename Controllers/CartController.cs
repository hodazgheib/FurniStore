using Microsoft.AspNetCore.Mvc;
using FurniStore.Data;
using FurniStore.Models;
using Microsoft.EntityFrameworkCore;

namespace FurniStore.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;

        public static List<CartItem> Cart = new List<CartItem>();

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View(Cart);
        }

        public async Task<IActionResult> Add(int id)
        {
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            var existingItem = Cart.FirstOrDefault(c => c.ProductId == id);

            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                Cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    Product = product,
                    Quantity = 1
                });
            }

            return RedirectToAction("Index");
        }


        public IActionResult Increase(int id)
        {
            var item = Cart.FirstOrDefault(c => c.ProductId == id);

            if (item != null)
            {
                item.Quantity++;
            }

            return RedirectToAction("Index");
        }

        public IActionResult Decrease(int id)
        {
            var item = Cart.FirstOrDefault(c => c.ProductId == id);

            if (item != null)
            {
                item.Quantity--;

                if (item.Quantity <= 0)
                {
                    Cart.Remove(item);
                }
            }

            return RedirectToAction("Index");
        }
        public IActionResult Remove(int id)
        {
            var item = Cart.FirstOrDefault(c => c.ProductId == id);

            if (item != null)
            {
                Cart.Remove(item);
            }

            return RedirectToAction("Index");
        }
    }
}