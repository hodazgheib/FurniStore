using FurniStore.Data;
using FurniStore.Models;
using FurniStore.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace FurniStore.Controllers
{
    public class CheckoutController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CheckoutController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index(string? couponCode)
        {
            decimal subtotal = CartController.Cart.Sum(
                item => item.Product.Price * item.Quantity);

            decimal discount = 0;
            decimal total = subtotal;

            var model = new CheckoutViewModel();

            if (!string.IsNullOrWhiteSpace(couponCode))
            {
                model.CouponCode = couponCode;

                var coupon = _context.Coupons
                    .FirstOrDefault(c => c.Code == couponCode);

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
        public IActionResult Index(CheckoutViewModel model, string action)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Subtotal = CartController.Cart.Sum(item => item.Product.Price * item.Quantity);
                ViewBag.Discount = 0;
                ViewBag.Total = ViewBag.Subtotal;

                return View(model);
            }

            decimal total = CartController.Cart.Sum(item => item.Product.Price * item.Quantity);

            decimal discount = 0;

            if (!string.IsNullOrWhiteSpace(model.CouponCode))
            {
                var coupon = _context.Coupons
                    .FirstOrDefault(c => c.Code == model.CouponCode);

                if (coupon != null)
                {
                    discount = total * (coupon.DiscountPercentage / 100);
                    total -= discount;
                }
                else
                {
                    ViewBag.Subtotal = CartController.Cart.Sum(item => item.Product.Price * item.Quantity);
                    ViewBag.Discount = 0;
                    ViewBag.Total = total;

                    ModelState.AddModelError("CouponCode", "Invalid coupon code.");
                    return View(model);
                }
            }

            ViewBag.Subtotal = CartController.Cart.Sum(item => item.Product.Price * item.Quantity);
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
            _context.SaveChanges();

            // Save each product in the order
            foreach (var cartItem in CartController.Cart)
            {
                OrderItem orderItem = new OrderItem
                {
                    OrderId = order.Id,
                    ProductId = cartItem.ProductId,
                    Quantity = cartItem.Quantity,
                    UnitPrice = cartItem.Product.Price
                };

                _context.OrderItems.Add(orderItem);
            }

            _context.SaveChanges();

            // Clear the cart
            CartController.Cart.Clear();

            return RedirectToAction("Success");
        }

        public IActionResult Success()
        {
            return View();
        }
    }
}