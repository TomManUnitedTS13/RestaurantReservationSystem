using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantReservationSystem.Models;
using RestaurantReservationSystem.ViewModels;   

namespace RestaurantReservationSystem.Controllers
{
    public class RegisterController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly IWebHostEnvironment _environment;

        public RegisterController(UserManager<User> userManager,SignInManager<User> signInManager,IWebHostEnvironment 
            environment)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _environment = environment;
        }

        [AllowAnonymous]
        [HttpGet]
        [Route("Auth/Register")]
        public IActionResult Index()
        {
            return View("~/Views/Authentication/Register/Register.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("Auth/Register")]
        public async Task<IActionResult> Index(RegisterViewModel model)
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

                return View("~/Views/Authentication/Register/Register.cshtml", model);
            }
            var phone = model.Phone.Trim();
            var phoneExists = await _userManager.Users.AnyAsync(u => u.PhoneNumber == phone);
            if (phoneExists)
            {
                ViewData["ErrorMessage"] = "Số điện thoại này đã được đăng ký.";
                return View("~/Views/Authentication/Register/Register.cshtml", model);
            }
            var imagePath = "/images/default-avatar.svg";

            if (model.ImageFile is { Length: > 0 })
            {
                const long maxSize = 2 * 1024 * 1024;
                var extension = Path.GetExtension(model.ImageFile.FileName)
                    .ToLowerInvariant();

                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };

                if (model.ImageFile.Length > maxSize ||
                    !allowedExtensions.Contains(extension))
                {
                    ViewData["ErrorMessage"] =
                        "Ảnh phải có định dạng JPG, PNG hoặc WEBP và không quá 2 MB.";

                    return View("~/Views/Authentication/Register/Register.cshtml", model);
                }

                var folder = Path.Combine(
                    _environment.WebRootPath,
                    "uploads",
                    "avatars");

                Directory.CreateDirectory(folder);

                // Tạo tên mới, không dùng tên do người dùng gửi để lưu trên server.
                var fileName = $"{Guid.NewGuid():N}{extension}";
                var fullPath = Path.Combine(folder, fileName);

                await using (var stream = new FileStream(fullPath, FileMode.CreateNew))
                {
                    await model.ImageFile.CopyToAsync(stream);
                }

                imagePath = $"/uploads/avatars/{fileName}";
            }
            var user = new User
            {
                UserName = model.UserName.Trim(),
                Email = model.Email.Trim(),
                PhoneNumber = phone,
                Name = model.Name.Trim(),
                CreatedAt = DateTime.UtcNow,
                Image = imagePath
            };

            var createResult = await _userManager.CreateAsync(user, model.Password);

            if (!createResult.Succeeded)
            {
                foreach (var error in createResult.Errors)
                {
                    ViewData["ErrorMessage"] += error.Description + "<br/>";
                }
                return View("~/Views/Authentication/Register/Register.cshtml", model);
            }

            var roleResult = await _userManager.AddToRoleAsync(user, "Customer");

            if (!roleResult.Succeeded)
            {
                // Tránh để lại tài khoản mới tạo nhưng chưa có role.
                await _userManager.DeleteAsync(user);

                foreach (var error in roleResult.Errors)
                {
                    ViewData["ErrorMessage"] += error.Description + "<br/>";
                }

                return View("~/Views/Authentication/Register/Register.cshtml", model);
            }

            return RedirectToAction("Index", "Login");
        }
    }
}