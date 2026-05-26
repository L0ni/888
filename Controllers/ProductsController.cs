using _111.Data;
using _111.Models;
using Microsoft.AspNetCore.Mvc;

namespace _111.Controllers
{
    public class ProductsController : Controller
    {
        private readonly AppDbContext _context;

        public ProductsController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string? search, string? category, string? sort)
        {
            var role = HttpContext.Session.GetString("UserRole");

            if (role == null)
                return RedirectToAction("Login", "Account");

            var products = _context.Products.AsQueryable();

            bool canUseFilters = role == "Менеджер" || role == "Администратор";

            if (canUseFilters)
            {
                if (!string.IsNullOrWhiteSpace(search))
                {
                    products = products.Where(p =>
                        p.Name.Contains(search) ||
                        p.Description!.Contains(search) ||
                        p.Article.Contains(search));
                }

                if (!string.IsNullOrWhiteSpace(category))
                {
                    products = products.Where(p => p.Category == category);
                }

                products = sort switch
                {
                    "price_asc" => products.OrderBy(p => p.Price),
                    "price_desc" => products.OrderByDescending(p => p.Price),
                    "discount_desc" => products.OrderByDescending(p => p.Discount),
                    "name" => products.OrderBy(p => p.Name),
                    _ => products
                };
            }

            ViewBag.Role = role;
            ViewBag.CanUseFilters = canUseFilters;
            ViewBag.Categories = _context.Products
                .Select(p => p.Category)
                .Distinct()
                .ToList();

            ViewData["Title"] = "Каталог товаров";

            return View(products.ToList());
        }

        public IActionResult Create()
        {
            if (!IsAdmin()) return Forbid();

            ViewData["Title"] = "Добавление товара";
            return View();
        }

        [HttpPost]
        public IActionResult Create(Product product)
        {
            if (!IsAdmin()) return Forbid();

            if (ModelState.IsValid)
            {
                _context.Products.Add(product);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(product);
        }

        public IActionResult Edit(string id)
        {
            if (!IsAdmin()) return Forbid();

            var product = _context.Products.Find(id);
            if (product == null) return NotFound();

            ViewData["Title"] = "Редактирование товара";
            return View(product);
        }

        [HttpPost]
        public IActionResult Edit(Product product)
        {
            if (!IsAdmin()) return Forbid();

            if (ModelState.IsValid)
            {
                _context.Products.Update(product);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(product);
        }

        public IActionResult Delete(string id)
        {
            if (!IsAdmin()) return Forbid();

            var product = _context.Products.Find(id);
            if (product == null) return NotFound();

            ViewData["Title"] = "Удаление товара";
            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(string id)
        {
            if (!IsAdmin()) return Forbid();

            var product = _context.Products.Find(id);

            if (product != null)
            {
                _context.Products.Remove(product);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("UserRole") == "Администратор";
        }
    }
}
