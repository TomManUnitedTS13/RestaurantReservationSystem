using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantReservationSystem.Models;
using RestaurantReservationSystem.Views.Register;

namespace RestaurantReservationSystem.Controllers
{
    public class RegisterController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;

        public RegisterController(UserManager<User> userManager, SignInManager<User> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Index()
        {
            return View("~/Views/Register/Register.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(RegisterModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("~/Views/Register/Register.cshtml", model);
            }
            var phone = model.Phone.Trim();
            var phoneExists = await _userManager.Users.AnyAsync(u => u.PhoneNumber == phone);
            if (phoneExists)
            {
                ModelState.AddModelError(string.Empty, "Số điện thoại này đã được đăng ký.");
                return View("~/Views/Register/Register.cshtml", model);
            }
            var user = new User
            {
                UserName = model.UserName.Trim(),
                Email = model.Email.Trim(),
                PhoneNumber = phone,
                Name = model.Name.Trim(),
                CreatedAt = DateTime.UtcNow,
                Image = "/images/default-avatar.png"
            };

            var createResult = await _userManager.CreateAsync(user, model.Password);

            if (!createResult.Succeeded)
            {
                foreach (var error in createResult.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return View("~/Views/Register/Register.cshtml", model);
            }

            var roleResult = await _userManager.AddToRoleAsync(user, "Customer");

            if (!roleResult.Succeeded)
            {
                // Tránh để lại tài khoản mới tạo nhưng chưa có role.
                await _userManager.DeleteAsync(user);

                foreach (var error in roleResult.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                return View("~/Views/Register/Register.cshtml", model);
            }

            return RedirectToAction("Index", "Login");
        }
    }
}