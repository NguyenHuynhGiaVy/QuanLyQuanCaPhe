using CoffeeShopManagement.Data;
using CoffeeShopManagement.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoffeeShopManagement.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Dashboard()
        {
            DashboardViewModel vm = new DashboardViewModel();

            vm.TodayRevenue =
                _context.Orders
                .Where(x => x.OrderDate.Date == DateTime.Today)
                .Sum(x => (decimal?)x.TotalAmount) ?? 0;

            vm.TodayOrders =
                _context.Orders
                .Count(x => x.OrderDate.Date == DateTime.Today);

            vm.TotalCustomers =
                _context.Customers.Count();

            vm.TotalProducts =
                _context.Products.Count();

            vm.TotalEmployees =
                _context.Employees.Count();

            vm.TotalTables =
                _context.Tables.Count();

            return View(vm);
        }
    }
}