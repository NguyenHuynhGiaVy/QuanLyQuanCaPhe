using CoffeeShopManagement.Data;
using CoffeeShopManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoffeeShopManagement.Controllers
{
    public class SizeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SizeController(ApplicationDbContext context)
        {
            _context = context;
        }

        //==============================
        // INDEX
        //==============================

        public async Task<IActionResult> Index(string keyword)
        {
            var query = _context.Sizes.AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query = query.Where(x =>
                    x.SizeName.Contains(keyword));
            }

            ViewBag.Keyword = keyword;

            return View(await query
                .OrderBy(x => x.PriceAdjustment)
                .ToListAsync());
        }

        //==============================
        // CREATE
        //==============================

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Size model)
        {
            if (!ModelState.IsValid)
                return View(model);

            bool exists = await _context.Sizes
                .AnyAsync(x => x.SizeName == model.SizeName);

            if (exists)
            {
                ModelState.AddModelError("", "Size đã tồn tại.");
                return View(model);
            }

            _context.Sizes.Add(model);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Thêm Size thành công.";

            return RedirectToAction(nameof(Index));
        }

        //==============================
        // EDIT
        //==============================

        public async Task<IActionResult> Edit(int id)
        {
            var size = await _context.Sizes.FindAsync(id);

            if (size == null)
                return NotFound();

            return View(size);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Size model)
        {
            if (id != model.SizeId)
                return NotFound();

            if (!ModelState.IsValid)
                return View(model);

            bool exists = await _context.Sizes.AnyAsync(x =>
                x.SizeName == model.SizeName &&
                x.SizeId != model.SizeId);

            if (exists)
            {
                ModelState.AddModelError("", "Size đã tồn tại.");
                return View(model);
            }

            _context.Update(model);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Cập nhật thành công.";

            return RedirectToAction(nameof(Index));
        }

        //==============================
        // DELETE
        //==============================

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var size = await _context.Sizes
                .Include(x => x.ProductVariants)
                .FirstOrDefaultAsync(x => x.SizeId == id);

            if (size == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Không tìm thấy Size."
                });
            }

            if (size.ProductVariants.Any())
            {
                return Json(new
                {
                    success = false,
                    message = "Size đang được sử dụng."
                });
            }

            _context.Sizes.Remove(size);

            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = "Đã xóa Size."
            });
        }
    }
}