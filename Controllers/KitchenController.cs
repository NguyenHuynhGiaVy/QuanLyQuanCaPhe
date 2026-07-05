using CoffeeShopManagement.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoffeeShopManagement.Controllers
{
    [Authorize(Roles = "Admin,Barista")]
    public class KitchenController : Controller
    {
        private readonly ApplicationDbContext _context;

        public KitchenController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var orders = await _context.Orders

                .Include(x => x.Table)

                .Include(x => x.OrderDetails)
                    .ThenInclude(x => x.Product)

                .Include(x => x.OrderDetails)
                    .ThenInclude(x => x.Size)

                .Where(x => x.OrderStatus == "Pending")

                .OrderBy(x => x.OrderDate)

                .ToListAsync();

            return View(orders);
        }

        [HttpPost]
        public async Task<IActionResult> Preparing(int id)
        {
            var detail = await _context.OrderDetails.FindAsync(id);

            if (detail == null)
                return NotFound();

            detail.Status = "Preparing";

            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> Ready(int id)
        {
            var detail = await _context.OrderDetails.FindAsync(id);

            if (detail == null)
                return NotFound();

            detail.Status = "Ready";

            await _context.SaveChangesAsync();

            return Ok();
        }


    }
}
