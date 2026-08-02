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
        public IActionResult Index()
        {
            decimal total = CartController.Cart.Sum(item => item.Product.Price * item.Quantity);

            ViewBag.Subtotal = total;
            ViewBag.Discount = 0;
            ViewBag.Total = total;

            return View(new CheckoutViewModel());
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
                CustomerName = model.CustomerName,
                Email = model.Email,
                Address = model.Address,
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