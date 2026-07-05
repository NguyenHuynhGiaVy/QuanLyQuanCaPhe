using CoffeeShopManagement.Data;
using CoffeeShopManagement.Models;
using CoffeeShopManagement.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CoffeeShopManagement.Extensions;

namespace CoffeeShopManagement.Controllers
{
    [Authorize(Roles = "Admin,Cashier")]
    public class POSController : Controller
    {
        private readonly ApplicationDbContext _context;

        public POSController(ApplicationDbContext context)
        {
            _context = context;
        }

        //========================================================

        public async Task<IActionResult> Index(
            int? categoryId,
            string keyword = "")
        {
            POSViewModel vm = new();

            vm.CurrentTableId = HttpContext.Session.GetInt32("CurrentTable");

            vm.CategoryId = categoryId;

            vm.Keyword = keyword;

            vm.Tables = await _context.Tables
                .Where(x => x.IsActive)
                .OrderBy(x => x.TableName)
                .ToListAsync();

            vm.Categories = await _context.Categories
                .Where(x => x.IsActive)
                .OrderBy(x => x.CategoryName)
                .ToListAsync();

            vm.Sizes = await _context.Sizes
                //.Where(x => x.IsActive)
                .OrderBy(x => x.SizeId)
                .ToListAsync();

            vm.Toppings = await _context.Toppings
                //.Where(x => x.IsActive)
                .OrderBy(x => x.ToppingName)
                .ToListAsync();

            IQueryable<Product> query =
                _context.Products
                .Include(x => x.Category)
                .Where(x => x.Status);

            if (categoryId.HasValue)
            {
                query = query.Where(x => x.CategoryId == categoryId);
            }

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query = query.Where(x =>
                    x.ProductName.Contains(keyword));
            }

            vm.Products = await query
                .OrderBy(x => x.ProductName)
                .ToListAsync();

            return View(vm);
        }

        //========================================================

        [HttpPost]
        public async Task<IActionResult> SelectTable(int id)
        {
            HttpContext.Session.SetInt32("CurrentTable", id);

            var table = await _context.Tables.FindAsync(id);

            if (table != null)
            {
                table.Status = TableStatus.Serving;

                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(int id)
        {
            var tableId = HttpContext.Session.GetInt32("CurrentTable");

            if (tableId == null)
                return BadRequest();

            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound();

            var order = await GetCurrentOrder();

            if (order == null)
            {
                order = new Order
                {
                    TableId = tableId,
                    OrderDate = DateTime.Now,
                    OrderStatus = "Pending",
                    TotalAmount = 0
                };

                _context.Orders.Add(order);

                await _context.SaveChangesAsync();
            }

            var detail = await _context.OrderDetails
                .FirstOrDefaultAsync(x =>
                    x.OrderId == order.OrderId &&
                    x.ProductId == id);

            if (detail == null)
            {
                detail = new OrderDetail
                {
                    OrderId = order.OrderId,
                    ProductId = id,
                    Quantity = 1,
                    UnitPrice = product.BasePrice
                };

                _context.OrderDetails.Add(detail);
            }
            else
            {
                detail.Quantity++;
            }

            order.TotalAmount =
                await _context.OrderDetails
                    .Where(x => x.OrderId == order.OrderId)
                    .SumAsync(x => x.Quantity * x.UnitPrice);

            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> Increase(int id)
        {
            var order = await GetCurrentOrder();

            if (order == null)
                return BadRequest();

            var detail =
                await _context.OrderDetails
                .FirstOrDefaultAsync(x =>
                    x.OrderId == order.OrderId &&
                    x.ProductId == id);

            if (detail == null)
                return NotFound();

            detail.Quantity++;

            await UpdateOrderTotal(order);

            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> Decrease(int id)
        {
            var order = await GetCurrentOrder();

            if (order == null)
                return BadRequest();

            var detail =
                await _context.OrderDetails
                .FirstOrDefaultAsync(x =>
                    x.OrderId == order.OrderId &&
                    x.ProductId == id);

            if (detail == null)
                return NotFound();

            detail.Quantity--;

            if (detail.Quantity <= 0)
            {
                _context.OrderDetails.Remove(detail);
            }

            await _context.SaveChangesAsync();

            await UpdateOrderTotal(order);

            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var order = await GetCurrentOrder();

            if (order == null)
                return BadRequest();

            var detail =
                await _context.OrderDetails
                .FirstOrDefaultAsync(x =>
                    x.OrderId == order.OrderId &&
                    x.ProductId == id);

            if (detail == null)
                return NotFound();

            _context.OrderDetails.Remove(detail);

            await _context.SaveChangesAsync();

            await UpdateOrderTotal(order);

            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> ClearCart()
        {
            HttpContext.Session.Remove("Cart");

            int? tableId = HttpContext.Session.GetInt32("CurrentTable");

            if (tableId != null)
            {
                var table = await _context.Tables.FindAsync(tableId);

                if (table != null)
                {
                    table.Status = TableStatus.Empty;

                    await _context.SaveChangesAsync();
                }
            }

            HttpContext.Session.Remove("CurrentTable");

            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> Checkout()
        {
            var order = await GetCurrentOrder();

            if (order == null)
                return BadRequest();

            order.OrderStatus = "Completed";

            order.CheckOutTime = DateTime.Now;

            await UpdateOrderTotal(order);

            var table = await _context.Tables.FindAsync(order.TableId);

            if (table != null)
            {
                table.Status = TableStatus.Empty;
            }

            await _context.SaveChangesAsync();

            return Ok();
        }

        private string GetCartKey()
        {
            var tableId = HttpContext.Session.GetInt32("CurrentTable");

            if (tableId == null)
                return "Cart_Default";

            return $"Cart_{tableId}";
        }

        private async Task<Order?> GetCurrentOrder()
        {
            var tableId = HttpContext.Session.GetInt32("CurrentTable");

            if (tableId == null)
                return null;

            return await _context.Orders
                .Include(x => x.OrderDetails)
                .FirstOrDefaultAsync(x =>
                    x.TableId == tableId &&
                    x.OrderStatus == "Pending");
        }

        private async Task UpdateOrderTotal(Order order)
        {
            order.TotalAmount =
                await _context.OrderDetails
                .Where(x => x.OrderId == order.OrderId)
                .SumAsync(x => x.Quantity * x.UnitPrice);

            order.FinalAmount =
                order.TotalAmount
                - order.Discount
                + order.VAT;

            await _context.SaveChangesAsync();
        }
    }
}