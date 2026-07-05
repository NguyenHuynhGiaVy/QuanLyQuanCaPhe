using CoffeeShopManagement.Data;
using CoffeeShopManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CoffeeShopManagement.Controllers
{
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public ProductController(
            ApplicationDbContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        //============================
        // INDEX
        //============================

        public async Task<IActionResult> Index(
            string keyword,
            int? categoryId)
        {
            var query = _context.Products

                .Include(x => x.Category)

                .Include(x => x.ProductVariants)

                .AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(x =>
                    x.ProductName.Contains(keyword));
            }

            if (categoryId != null)
            {
                query = query.Where(x =>
                    x.CategoryId == categoryId);
            }

            ViewBag.Categories =
                await _context.Categories
                .OrderBy(x => x.CategoryName)
                .ToListAsync();

            ViewBag.Keyword = keyword;
            ViewBag.CategoryId = categoryId;

            return View(await query
                .OrderBy(x => x.ProductName)
                .ToListAsync());
        }

        //============================
        // CREATE
        //============================

        public IActionResult Create()
        {
            ViewBag.CategoryId = new SelectList(
                _context.Categories
                .Where(x => x.IsActive),
                "CategoryId",
                "CategoryName");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
    Product model,
    IFormFile? ImageFile)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.CategoryId =
                    new SelectList(_context.Categories,
                    "CategoryId",
                    "CategoryName",
                    model.CategoryId);

                return View(model);
            }

            if (ImageFile != null)
            {
                string folder = Path.Combine(
                    _environment.WebRootPath,
                    "images/products");

                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string fileName =
                    Guid.NewGuid()
                    + Path.GetExtension(ImageFile.FileName);

                string path =
                    Path.Combine(folder, fileName);

                using (var stream =
                    new FileStream(path, FileMode.Create))
                {
                    await ImageFile.CopyToAsync(stream);
                }

                model.ImageUrl =
                    "/images/products/" + fileName;
            }

            model.CreatedDate = DateTime.Now;

            _context.Products.Add(model);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Thêm sản phẩm thành công.";

            return RedirectToAction(nameof(Index));
        }

        //========================================
        // EDIT
        //========================================

        public async Task<IActionResult> Edit(int id)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(x => x.ProductId == id);

            if (product == null)
                return NotFound();

            ViewBag.CategoryId = new SelectList(
                _context.Categories.Where(x => x.IsActive),
                "CategoryId",
                "CategoryName",
                product.CategoryId);

            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
    int id,
    Product model,
    IFormFile? ImageFile)
        {
            if (id != model.ProductId)
                return NotFound();

            if (!ModelState.IsValid)
            {
                ViewBag.CategoryId = new SelectList(
                    _context.Categories,
                    "CategoryId",
                    "CategoryName",
                    model.CategoryId);

                return View(model);
            }

            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound();

            bool exists = await _context.Products.AnyAsync(x =>
                x.ProductName == model.ProductName &&
                x.ProductId != model.ProductId);

            if (exists)
            {
                ModelState.AddModelError("", "Tên sản phẩm đã tồn tại.");

                ViewBag.CategoryId = new SelectList(
                    _context.Categories,
                    "CategoryId",
                    "CategoryName",
                    model.CategoryId);

                return View(model);
            }

            product.ProductName = model.ProductName;
            product.Description = model.Description;
            product.BasePrice = model.BasePrice;
            product.CategoryId = model.CategoryId;
            //product.IsActive = model.IsActive;

            //-------------------------------------
            // Upload ảnh mới
            //-------------------------------------

            if (ImageFile != null && ImageFile.Length > 0)
            {
                if (!string.IsNullOrEmpty(product.ImageUrl))
                {
                    string oldFile = Path.Combine(
                        _environment.WebRootPath,
                        product.ImageUrl.TrimStart('/').Replace("/", "\\"));

                    if (System.IO.File.Exists(oldFile))
                    {
                        System.IO.File.Delete(oldFile);
                    }
                }

                string folder = Path.Combine(
                    _environment.WebRootPath,
                    "images",
                    "products");

                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string fileName =
                    Guid.NewGuid().ToString()
                    + Path.GetExtension(ImageFile.FileName);

                string path = Path.Combine(folder, fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await ImageFile.CopyToAsync(stream);
                }

                product.ImageUrl = "/images/products/" + fileName;
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Cập nhật sản phẩm thành công.";

            return RedirectToAction(nameof(Index));
        }

        //=====================================
        // DELETE
        //=====================================

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products
                .Include(x => x.OrderDetails)
                .FirstOrDefaultAsync(x => x.ProductId == id);

            if (product == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Không tìm thấy sản phẩm."
                });
            }

            // Không cho xóa nếu đã có trong đơn hàng
            if (product.OrderDetails.Any())
            {
                return Json(new
                {
                    success = false,
                    message = "Sản phẩm đã tồn tại trong đơn hàng, không thể xóa."
                });
            }

            // Xóa ảnh
            if (!string.IsNullOrEmpty(product.ImageUrl))
            {
                string imagePath = Path.Combine(
                    _environment.WebRootPath,
                    product.ImageUrl.TrimStart('/')
                        .Replace("/", Path.DirectorySeparatorChar.ToString()));

                if (System.IO.File.Exists(imagePath))
                {
                    System.IO.File.Delete(imagePath);
                }
            }

            _context.Products.Remove(product);

            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = "Đã xóa sản phẩm thành công."
            });
        }
    }
}