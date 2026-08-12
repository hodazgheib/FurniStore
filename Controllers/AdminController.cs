using FurniStore.Data;
using FurniStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FurniStore.Controllers
{
    public class AdminController : Controller
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ApplicationDbContext _context;

        public AdminController(
            SignInManager<IdentityUser> signInManager,
            UserManager<IdentityUser> userManager,
            ApplicationDbContext context)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _context = context;
        }
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Users()
        {
            var adminUsers = await _userManager.GetUsersInRoleAsync("Admin");

            var adminIds = adminUsers
                .Select(u => u.Id)
                .ToList();

            var users = await _userManager.Users
                .Where(u => !adminIds.Contains(u.Id))
                .ToListAsync();

            return View(users);
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Index()
        {
            return View("Login");
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login(
            string email,
            string password)
        {
            var user = await _userManager.FindByEmailAsync(email);

            if (user == null ||
                !await _userManager.IsInRoleAsync(user, "Admin"))
            {
                ViewBag.Error = "Invalid admin email or password.";
                return View("Login");
            }

            var result = await _signInManager.PasswordSignInAsync(
                user,
                password,
                isPersistent: false,
                lockoutOnFailure: false);

            if (!result.Succeeded)
            {
                ViewBag.Error = "Invalid admin email or password.";
                return View("Login");
            }

            return RedirectToAction("Dashboard");
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Dashboard()
        {
            var users = _userManager.Users
    .Count(u => !_context.UserRoles
        .Any(ur => ur.UserId == u.Id &&
                   _context.Roles
                       .Any(r => r.Id == ur.RoleId && r.Name == "Admin")));
            var orders = _context.Orders.Count();
            var totalSales = _context.Orders.Sum(o => (decimal?)o.TotalAmount) ?? 0;

            ViewBag.TotalUsers = users;
            ViewBag.TotalOrders = orders;
            ViewBag.TotalSales = totalSales;

            return View();
        }
        [Authorize(Roles = "Admin")]
        public IActionResult Products()
        {
            var products = _context.Products.ToList();

            return View(products);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Orders()
        {
            var orders = await _context.Orders
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View(orders);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> OrderDetails(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult CreateProduct()
        {
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateProduct(
      Product product,
      IFormFile? imageFile)
        {
            if (imageFile != null && imageFile.Length > 0)
            {
                string uploadsFolder = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot",
                    "images",
                    "products");

                Directory.CreateDirectory(uploadsFolder);

                string uniqueFileName =
                    Guid.NewGuid().ToString() +
                    Path.GetExtension(imageFile.FileName);

                string filePath = Path.Combine(
                    uploadsFolder,
                    uniqueFileName);

                using (var fileStream = new FileStream(
                    filePath,
                    FileMode.Create))
                {
                    await imageFile.CopyToAsync(fileStream);
                }

                product.ImageUrl =
     "products/" + uniqueFileName;
            }

            if (!ModelState.IsValid)
            {
                return View(product);
            }

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return RedirectToAction("Products");
        }
        [Authorize(Roles = "Admin")]
        public IActionResult Coupons()
        {
            var coupons = _context.Coupons.ToList();
            return View(coupons);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult CreateCoupon()
        {
            return View();
        }
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> EditProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProduct(
            Product product,
            IFormFile? imageFile)
        {
            var existingProduct =
                await _context.Products.FindAsync(product.Id);

            if (existingProduct == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(product);
            }

            existingProduct.Name = product.Name;
            existingProduct.Price = product.Price;
            existingProduct.Description = product.Description;
            existingProduct.Quantity = product.Quantity;

            // Only replace the image if the Admin selected a new one
            if (imageFile != null && imageFile.Length > 0)
            {
                string uploadsFolder = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot",
                    "images",
                    "products");

                Directory.CreateDirectory(uploadsFolder);

                string uniqueFileName =
                    Guid.NewGuid().ToString() +
                    Path.GetExtension(imageFile.FileName);

                string filePath = Path.Combine(
                    uploadsFolder,
                    uniqueFileName);

                using (var fileStream =
                       new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(fileStream);
                }

                existingProduct.ImageUrl =
                    "products/" + uniqueFileName;
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("Products");
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return RedirectToAction("Products");
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> EditCoupon(int id)
        {
            var coupon = await _context.Coupons.FindAsync(id);

            if (coupon == null)
            {
                return NotFound();
            }

            return View(coupon);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCoupon(Coupon coupon)
        {
            if (!ModelState.IsValid)
            {
                return View(coupon);
            }

            bool duplicateCode = _context.Coupons
                .Any(c => c.Code == coupon.Code && c.Id != coupon.Id);

            if (duplicateCode)
            {
                ModelState.AddModelError(
                    "Code",
                    "This coupon code already exists.");

                return View(coupon);
            }

            _context.Coupons.Update(coupon);
            await _context.SaveChangesAsync();

            return RedirectToAction("Coupons");
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCoupon(int id)
        {
            var coupon = await _context.Coupons.FindAsync(id);

            if (coupon == null)
            {
                return NotFound();
            }

            _context.Coupons.Remove(coupon);
            await _context.SaveChangesAsync();

            return RedirectToAction("Coupons");
        }
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCoupon(Coupon coupon)
        {
            if (!ModelState.IsValid)
            {
                return View(coupon);
            }

            // Prevent duplicate coupon codes
            bool exists = _context.Coupons
                .Any(c => c.Code == coupon.Code);

            if (exists)
            {
                ModelState.AddModelError(
                    "Code",
                    "This coupon code already exists.");

                return View(coupon);
            }

            _context.Coupons.Add(coupon);
            await _context.SaveChangesAsync();

            return RedirectToAction("Coupons");
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();

            return RedirectToAction("Index");
        }
    }
}