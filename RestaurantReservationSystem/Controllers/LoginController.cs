using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantReservationSystem.Models;
using RestaurantReservationSystem.ViewModels;
using RestaurantReservationSystem.Views.Login;

namespace RestaurantReservationSystem.Controllers
{
    public class LoginController : Controller   
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;

        public LoginController(UserManager<User> userManager, SignInManager<User> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Index()            
        {
            return View("~/Views/Login/Login.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewData["ErrorMessage"] = string.Join(
                "\n",
                ModelState.Values
                    .SelectMany(value => value.Errors)
                    .Select(error => error.ErrorMessage)
                    .Where(message => !string.IsNullOrWhiteSpace(message))
                    .Distinct());

                return View("~/Views/Login/Login.cshtml", model);
            }

            var phone = model.Phone.Trim();

            var user = await _userManager.Users.SingleOrDefaultAsync(u => u.PhoneNumber == phone);

            if (user == null)
            {
                ViewData["ErrorMessage"] = "Số điện thoại hoặc mật khẩu không đúng.";
                return View("~/Views/Login/Login.cshtml", model);
            }

            var result = await _signInManager.PasswordSignInAsync(
                            user,
                            model.Password,
                            model.RememberMe,
                            lockoutOnFailure: true);

            if (result.Succeeded)
            {
                return RedirectToAction("Index", "Home");
            }
            else if (result.IsLockedOut)
            {
                ViewData["ErrorMessage"] = "Tài khoản của bạn tạm thời bị khóa. Vui lòng thử lại sau.";
            }
            else
            {
                ViewData["ErrorMessage"] = "Số điện thoại hoặc mật khẩu không đúng.";
            }

            return View("~/Views/Login/Login.cshtml", model);
        }
    }
}