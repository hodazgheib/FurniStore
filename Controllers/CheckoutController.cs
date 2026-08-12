using FurniStore.Data;
using FurniStore.Models;
using FurniStore.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FurniStore.Controllers
{
    [Authorize]
    public class CheckoutController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public CheckoutController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? couponCode)
        {
            var userId = _userManager.GetUserId(User);

            var cart = await _context.CartItems
                .Include(c => c.Product)
                .Where(c => c.UserId == userId)
                .ToListAsync();
            ViewBag.Cart = cart;

            decimal subtotal = cart.Sum(
                item => item.Product!.Price * item.Quantity);

            decimal discount = 0;
            decimal total = subtotal;

            var model = new CheckoutViewModel();

            if (!string.IsNullOrWhiteSpace(couponCode))
            {
                model.CouponCode = couponCode;

                var coupon = await _context.Coupons
                    .FirstOrDefaultAsync(c => c.Code == couponCode);

                if (coupon != null)
                {
                    discount = subtotal * (coupon.DiscountPercentage / 100);
                    total = subtotal - discount;
                }
                else
                {
                    ModelState.AddModelError(
                        "CouponCode",
                        "Invalid coupon code.");
                }
            }

            ViewBag.Subtotal = subtotal;
            ViewBag.Discount = discount;
            ViewBag.Total = total;

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Index(
            CheckoutViewModel model,
            string action)
        {
            var userId = _userManager.GetUserId(User);

            var cart = await _context.CartItems
                .Include(c => c.Product)
                .Where(c => c.UserId == userId)
                .ToListAsync();
            ViewBag.Cart = cart;

            decimal subtotal = cart.Sum(
                item => item.Product!.Price * item.Quantity);

            decimal discount = 0;
            decimal total = subtotal;

            if (!ModelState.IsValid)
            {
                ViewBag.Subtotal = subtotal;
                ViewBag.Discount = discount;
                ViewBag.Total = total;

                return View(model);
            }

            if (!string.IsNullOrWhiteSpace(model.CouponCode))
            {
                var coupon = await _context.Coupons
                    .FirstOrDefaultAsync(c => c.Code == model.CouponCode);

                if (coupon != null)
                {
                    discount = subtotal * (coupon.DiscountPercentage / 100);
                    total = subtotal - discount;
                }
                else
                {
                    ViewBag.Subtotal = subtotal;
                    ViewBag.Discount = 0;
                    ViewBag.Total = subtotal;

                    ModelState.AddModelError(
                        "CouponCode",
                        "Invalid coupon code.");

                    return View(model);
                }
            }

            ViewBag.Subtotal = subtotal;
            ViewBag.Discount = discount;
            ViewBag.Total = total;

            if (action == "coupon")
            {
                return View(model);
            }

            Order order = new Order
            {
                Country = model.Country,
                FirstName = model.FirstName,
                LastName = model.LastName,
                CompanyName = model.CompanyName,
                Address = model.Address,
                Apartment = model.Apartment,
                StateCountry = model.StateCountry,
                PostalZip = model.PostalZip,
                Email = model.Email,
                Phone = model.Phone,
                OrderNotes = model.OrderNotes,
                OrderDate = DateTime.Now,
                TotalAmount = total
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            // Save each product in the order
            foreach (var cartItem in cart)
            {
                if (cartItem.Product == null)
                {
                    continue;
                }

                // Final stock check before completing order
                if (cartItem.Quantity > cartItem.Product.Quantity)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        $"Not enough stock available for {cartItem.Product.Name}.");

                    ViewBag.Cart = cart;
                    ViewBag.Subtotal = subtotal;
                    ViewBag.Discount = discount;
                    ViewBag.Total = total;

                    return View(model);
                }

                OrderItem orderItem = new OrderItem
                {
                    OrderId = order.Id,
                    ProductId = cartItem.ProductId,
                    Quantity = cartItem.Quantity,
                    UnitPrice = cartItem.Product.Price
                };

                _context.OrderItems.Add(orderItem);

                // Reduce available stock
                cartItem.Product.Quantity -= cartItem.Quantity;
            }

            await _context.SaveChangesAsync();

            // Clear ONLY the current user's cart
            _context.CartItems.RemoveRange(cart);
            await _context.SaveChangesAsync();

            return RedirectToAction("Success");
        }

        public IActionResult Success()
        {
            return View();
        }
    }
}