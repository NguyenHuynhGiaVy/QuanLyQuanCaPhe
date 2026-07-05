using CoffeeShopManagement.Data;
using CoffeeShopManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoffeeShopManagement.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CategoryController(ApplicationDbContext context)
        {
            _context = context;
        }

        //=========================
        // DANH SÁCH
        //=========================

        public async Task<IActionResult> Index(string keyword)
        {
            var query = _context.Categories
                .Include(x => x.Products)
                .AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x => x.CategoryName.Contains(keyword));
            }

            var categories = await query
                .OrderBy(x => x.CategoryName)
                .ToListAsync();

            ViewBag.Keyword = keyword;

            return View(categories);
        }

        //=========================
        // CREATE
        //=========================

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category model)
        {
            if (!ModelState.IsValid)
                return View(model);

            bool exists = await _context.Categories
                .AnyAsync(x => x.CategoryName == model.CategoryName);

            if (exists)
            {
                ModelState.AddModelError("", "Tên danh mục đã tồn tại.");
                return View(model);
            }

            model.IsActive = true;

            _context.Categories.Add(model);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Thêm danh mục thành công.";

            return RedirectToAction(nameof(Index));
        }

        //=========================
        // EDIT
        //=========================

        public async Task<IActionResult> Edit(int id)
        {
            var category = await _context.Categories.FindAsync(id);

            if (category == null)
                return NotFound();

            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Category model)
        {
            if (id != model.CategoryId)
                return NotFound();

            if (!ModelState.IsValid)
                return View(model);

            bool exists = await _context.Categories
                .AnyAsync(x => x.CategoryName == model.CategoryName &&
                               x.CategoryId != model.CategoryId);

            if (exists)
            {
                ModelState.AddModelError("", "Tên danh mục đã tồn tại.");
                return View(model);
            }

            _context.Update(model);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Cập nhật thành công.";

            return RedirectToAction(nameof(Index));
        }

        //=========================
        // DELETE
        //=========================

        public async Task<IActionResult> Delete(int id)
        {
            var category = await _context.Categories
                .Include(x => x.Products)
                .FirstOrDefaultAsync(x => x.CategoryId == id);

            if (category == null)
                return NotFound();

            return View(category);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var category = await _context.Categories
                .Include(x => x.Products)
                .FirstOrDefaultAsync(x => x.CategoryId == id);

            if (category == null)
                return NotFound();

            if (category.Products.Any())
            {
                TempData["Error"] =
                    "Không thể xóa vì danh mục vẫn còn sản phẩm.";

                return RedirectToAction(nameof(Index));
            }

            _context.Categories.Remove(category);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Đã xóa danh mục.";

            return RedirectToAction(nameof(Index));
        }
    }
}