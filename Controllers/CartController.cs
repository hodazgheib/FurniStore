using Microsoft.AspNetCore.Mvc;
using FurniStore.Data;
using FurniStore.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace FurniStore.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public CartController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var cart = await _context.CartItems
                .Include(c => c.Product)
                .Where(c => c.UserId == userId)
                .ToListAsync();

            return View(cart);
        }

        public async Task<IActionResult> Add(int id)
        {
            var userId = _userManager.GetUserId(User);

            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            // Product is sold out
            if (product.Quantity <= 0)
            {
                TempData["CartMessage"] = "This product is out of stock.";
                return RedirectToAction("Index", "Products");
            }

            var existingItem = await _context.CartItems
                .FirstOrDefaultAsync(c =>
                    c.ProductId == id &&
                    c.UserId == userId);

            if (existingItem != null)
            {
                // Do not allow cart quantity to exceed stock
                if (existingItem.Quantity >= product.Quantity)
                {
                    TempData["CartMessage"] =
                        $"Only {product.Quantity} item(s) available in stock.";

                    return RedirectToAction("Index");
                }

                existingItem.Quantity++;
            }
            else
            {
                _context.CartItems.Add(new CartItem
                {
                    ProductId = product.Id,
                    Quantity = 1,
                    UserId = userId!
                });
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Increase(int id)
        {
            var userId = _userManager.GetUserId(User);

            var item = await _context.CartItems
                .Include(c => c.Product)
                .FirstOrDefaultAsync(c =>
                    c.ProductId == id &&
                    c.UserId == userId);

            if (item != null && item.Product != null)
            {
                if (item.Quantity >= item.Product.Quantity)
                {
                    TempData["CartMessage"] =
                        $"Only {item.Product.Quantity} item(s) available in stock.";

                    return RedirectToAction("Index");
                }

                item.Quantity++;

                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Decrease(int id)
        {
            var userId = _userManager.GetUserId(User);

            var item = await _context.CartItems
                .FirstOrDefaultAsync(c =>
                    c.ProductId == id &&
                    c.UserId == userId);

            if (item != null)
            {
                item.Quantity--;

                if (item.Quantity <= 0)
                {
                    _context.CartItems.Remove(item);
                }

                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Remove(int id)
        {
            var userId = _userManager.GetUserId(User);

            var item = await _context.CartItems
                .FirstOrDefaultAsync(c =>
                    c.ProductId == id &&
                    c.UserId == userId);

            if (item != null)
            {
                _context.CartItems.Remove(item);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }
    }
}