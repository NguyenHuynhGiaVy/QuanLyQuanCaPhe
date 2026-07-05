using Microsoft.AspNetCore.Mvc;

namespace CoffeeShopManagement.Controllers
{
    public class ErrorController : Controller
    {
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}