using CoffeeShopManagement.Data;
using CoffeeShopManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoffeeShopManagement.Controllers
{
    public class TableController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TableController(ApplicationDbContext context)
        {
            _context = context;
        }

        //===========================
        // INDEX
        //===========================

        public async Task<IActionResult> Index(string keyword)
        {
            var query = _context.Tables.AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x =>
                    x.TableName.Contains(keyword));
            }

            ViewBag.Keyword = keyword;

            return View(await query
                .OrderBy(x => x.TableName)
                .ToListAsync());
        }

        //===========================
        // CREATE
        //===========================

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Table model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _context.Tables.Add(model);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Đã thêm bàn.";

            return RedirectToAction(nameof(Index));
        }

        //===========================
        // EDIT
        //===========================

        public async Task<IActionResult> Edit(int id)
        {
            var table = await _context.Tables.FindAsync(id);

            if (table == null)
                return NotFound();

            return View(table);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Table model)
        {
            if (id != model.TableId)
                return NotFound();

            if (!ModelState.IsValid)
                return View(model);

            _context.Update(model);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Cập nhật thành công.";

            return RedirectToAction(nameof(Index));
        }

        //===========================
        // DELETE
        //===========================

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var table = await _context.Tables
                .Include(x => x.Orders)
                .FirstOrDefaultAsync(x => x.TableId == id);

            if (table == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Không tìm thấy bàn."
                });
            }

            if (table.Orders.Any())
            {
                return Json(new
                {
                    success = false,
                    message = "Bàn đã có lịch sử đơn hàng."
                });
            }

            _context.Tables.Remove(table);

            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = "Đã xóa bàn."
            });
        }

    }
}