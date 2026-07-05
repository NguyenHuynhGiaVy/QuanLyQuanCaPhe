using CoffeeShopManagement.Data;
using CoffeeShopManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoffeeShopManagement.Controllers
{
    public class ToppingController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ToppingController(ApplicationDbContext context)
        {
            _context = context;
        }

        //==========================
        // INDEX
        //==========================

        public async Task<IActionResult> Index(string keyword)
        {
            var query = _context.Toppings.AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query = query.Where(x =>
                    x.ToppingName.Contains(keyword));
            }

            ViewBag.Keyword = keyword;

            return View(await query
                .OrderBy(x => x.ToppingName)
                .ToListAsync());
        }

        //==========================
        // CREATE
        //==========================

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Topping model)
        {
            if (!ModelState.IsValid)
                return View(model);

            bool exists = await _context.Toppings.AnyAsync(x =>
                x.ToppingName == model.ToppingName);

            if (exists)
            {
                ModelState.AddModelError("", "Tên topping đã tồn tại.");
                return View(model);
            }

            _context.Toppings.Add(model);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Thêm topping thành công.";

            return RedirectToAction(nameof(Index));
        }

        //==========================
        // EDIT
        //==========================

        public async Task<IActionResult> Edit(int id)
        {
            var topping = await _context.Toppings.FindAsync(id);

            if (topping == null)
                return NotFound();

            return View(topping);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Topping model)
        {
            if (id != model.ToppingId)
                return NotFound();

            if (!ModelState.IsValid)
                return View(model);

            bool exists = await _context.Toppings.AnyAsync(x =>
                x.ToppingName == model.ToppingName &&
                x.ToppingId != model.ToppingId);

            if (exists)
            {
                ModelState.AddModelError("", "Tên topping đã tồn tại.");
                return View(model);
            }

            _context.Update(model);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Cập nhật thành công.";

            return RedirectToAction(nameof(Index));
        }

        //==========================
        // DELETE
        //==========================

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var topping = await _context.Toppings
                .Include(x => x.OrderDetailToppings)
                .FirstOrDefaultAsync(x => x.ToppingId == id);

            if (topping == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Không tìm thấy topping."
                });
            }

            if (topping.OrderDetailToppings.Any())
            {
                return Json(new
                {
                    success = false,
                    message = "Topping đang được sử dụng."
                });
            }

            _context.Toppings.Remove(topping);

            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = "Đã xóa topping."
            });
        }
    }
}