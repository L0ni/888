using _111.Data;
using _111.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace ShoeStore.Controllers
{
    public class OrdersController : Controller
    {
        private readonly AppDbContext _context;

        public OrdersController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var role = HttpContext.Session.GetString("UserRole");

            if (role != "Менеджер" && role != "Администратор")
                return Forbid();

            ViewBag.Role = role;
            ViewData["Title"] = "Заказы";

            var orders = _context.Orders
                .Include(o => o.Product)
                .ToList();

            return View(orders);
        }

        public IActionResult Create()
        {
            if (!IsAdmin()) return Forbid();

            ViewBag.Products = _context.Products.ToList();
            ViewData["Title"] = "Добавление заказа";

            return View();
        }

        [HttpPost]
        public IActionResult Create(Order order)
        {
            if (!IsAdmin()) return Forbid();

            if (ModelState.IsValid)
            {
                _context.Orders.Add(order);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.Products = _context.Products.ToList();
            return View(order);
        }

        public IActionResult Edit(int id)
        {
            if (!IsAdmin()) return Forbid();

            var order = _context.Orders.Find(id);
            if (order == null) return NotFound();

            ViewBag.Products = _context.Products.ToList();
            ViewData["Title"] = "Редактирование заказа";

            return View(order);
        }

        [HttpPost]
        public IActionResult Edit(Order order)
        {
            if (!IsAdmin()) return Forbid();

            if (ModelState.IsValid)
            {
                _context.Orders.Update(order);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.Products = _context.Products.ToList();
            return View(order);
        }

        public IActionResult Delete(int id)
        {
            if (!IsAdmin()) return Forbid();

            var order = _context.Orders.Find(id);
            if (order == null) return NotFound();

            ViewData["Title"] = "Удаление заказа";

            return View(order);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            if (!IsAdmin()) return Forbid();

            var order = _context.Orders.Find(id);

            if (order != null)
            {
                _context.Orders.Remove(order);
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