using CoffeeShopManagement.Models;
using CoffeeShopManagement.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoffeeShopManagement.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UsersController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        //------------------------------------------------

        public async Task<IActionResult> Index(string keyword = "")
        {
            var users = await _userManager.Users.ToListAsync();

            if (!string.IsNullOrEmpty(keyword))
            {
                users = users.Where(x =>
                    x.FullName.Contains(keyword) ||
                    x.Email.Contains(keyword))
                    .ToList();
            }

            List<UserViewModel> list = new();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);

                list.Add(new UserViewModel
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber,
                    Role = roles.FirstOrDefault() ?? "",
                    IsActive = user.IsActive
                });
            }

            return View(list);
        }


    }
}