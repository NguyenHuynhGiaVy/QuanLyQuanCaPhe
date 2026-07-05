using CoffeeShopManagement.Models;
using CoffeeShopManagement.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CoffeeShopManagement.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public AccountController(
            SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        //------------------------------------------------

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        //------------------------------------------------

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            ApplicationUser? user;

            if (model.UserName.Contains("@"))
            {
                user = await _userManager.FindByEmailAsync(model.UserName);
            }
            else
            {
                user = await _userManager.FindByNameAsync(model.UserName);
            }

            if (user == null)
            {
                ModelState.AddModelError("", "Sai tài khoản hoặc mật khẩu");
                return View(model);
            }

            if (!user.IsActive)
            {
                ModelState.AddModelError("", "Tài khoản đã bị khóa.");
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(
                user,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: true);

            if (!result.Succeeded)
            {
                ModelState.AddModelError("", "Sai tài khoản hoặc mật khẩu");
                return View(model);
            }

            return RedirectToAction("Index", "Home");
        }

        //------------------------------------------------

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();

            return RedirectToAction(nameof(Login));
        }

        //------------------------------------------------

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        //------------------------------------------------

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var checkEmail = await _userManager.FindByEmailAsync(model.Email);

            if (checkEmail != null)
            {
                ModelState.AddModelError("", "Email đã tồn tại.");
                return View(model);
            }

            var user = new ApplicationUser
            {
                FullName = model.FullName,
                UserName = model.Email,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                EmailConfirmed = true,
                IsActive = true,
                CreatedDate = DateTime.Now
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                var roles = await _userManager.GetRolesAsync(user);

                if (roles.Contains("Admin"))
                    return RedirectToAction("Dashboard", "Admin");

                if (roles.Contains("Manager"))
                    return RedirectToAction("Dashboard", "Manager");

                if (roles.Contains("Cashier"))
                    return RedirectToAction("Index", "POS");

                if (roles.Contains("Barista"))
                    return RedirectToAction("Index", "Kitchen");

                return RedirectToAction("Index", "Home");
            }

            //if (result.IsLockedOut)
            //{
            //    ModelState.AddModelError("", "Tài khoản đã bị khóa trong 15 phút.");
            //    return View(model);
            //}

            ModelState.AddModelError("", "Sai tài khoản hoặc mật khẩu.");

            return View(model);
        }

        public async Task<IActionResult> ChangeRole(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                return NotFound();

            return View(user);
        }

        public async Task<IActionResult> Lock(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                return NotFound();

            user.IsActive = false;

            await _userManager.UpdateAsync(user);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Unlock(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                return NotFound();

            user.IsActive = true;

            await _userManager.UpdateAsync(user);

            return RedirectToAction(nameof(Index));
        }

    }
}