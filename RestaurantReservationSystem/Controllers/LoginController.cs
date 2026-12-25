using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantReservationSystem.Models;
using RestaurantReservationSystem.ViewModels;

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
        [Route("Auth/Login")]
        public IActionResult Index()            
        {
            return View("~/Views/Authentication/Login/Login.cshtml");
        }

        [AllowAnonymous]
        [HttpGet]
        [Route("Auth/Forgot-Password")]
        public IActionResult ForgotPassword()
        {
            return View("~/Views/Authentication/Login/ForgotPassword.cshtml");
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("Auth/Forgot-Password")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
            {
                ViewData["ErrorMessage"] = "Vui lòng nhập số điện thoại";
                return View("~/Views/Authentication/Login/ForgotPassword.cshtml");
            }

            var user = await _userManager.Users.SingleOrDefaultAsync(
                u => u.PhoneNumber == phone.Trim());

            if (user == null)
            {
                ViewData["ErrorMessage"] = "Không tìm thấy tài khoản sử dụng số điện thoại này.";
                return View("~/Views/Authentication/Login/ForgotPassword.cshtml");
            }

            if (string.IsNullOrWhiteSpace(user.SecurityStamp))
            {
                user.SecurityStamp = Guid.NewGuid().ToString();
                user.ConcurrencyStamp ??= Guid.NewGuid().ToString();

                var updateResult = await _userManager.UpdateAsync(user);
                if (!updateResult.Succeeded)
                {
                    ViewData["ErrorMessage"] = string.Join(
                        "\n",
                        updateResult.Errors.Select(error => error.Description));
                    return View("~/Views/Authentication/Login/ForgotPassword.cshtml");
                }
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            return RedirectToAction(nameof(ResetPassword), new
            {
                userId = user.Id,
                token
            });
        }

        [AllowAnonymous]
        [HttpGet]
        [Route("Auth/Reset-Password")]
        public async Task<IActionResult> ResetPassword(int userId, string token)
        {
            if (userId <= 0 || string.IsNullOrWhiteSpace(token))
            {
                ViewData["ErrorMessage"] = "Liên kết đặt lại mật khẩu không hợp lệ.";
                return View("~/Views/Authentication/Login/ResetPassword.cshtml");
            }

            var user = await _userManager.FindByIdAsync(userId.ToString());

            if (user == null)
            {
                ViewData["ErrorMessage"] = "Liên kết đặt lại mật khẩu không hợp lệ.";
                return View("~/Views/Authentication/Login/ResetPassword.cshtml");
            }

            ViewData["UserId"] = userId;
            ViewData["Token"] = token;
            return View("~/Views/Authentication/Login/ResetPassword.cshtml");
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("Auth/Reset-Password")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(
            int userId,
            string token,
            string password,
            string confirmPassword)
        {
            if (userId <= 0 || string.IsNullOrWhiteSpace(token))
            {
                ViewData["ErrorMessage"] = "Liên kết đặt lại mật khẩu không hợp lệ.";
                return View("~/Views/Authentication/Login/ResetPassword.cshtml");
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                ViewData["ErrorMessage"] = "Vui lòng nhập mật khẩu mới.";
                ViewData["UserId"] = userId;
                ViewData["Token"] = token;
                return View("~/Views/Authentication/Login/ResetPassword.cshtml");
            }

            if (password != confirmPassword)
            {
                ViewData["ErrorMessage"] = "Mật khẩu xác nhận không khớp.";
                ViewData["UserId"] = userId;
                ViewData["Token"] = token;
                return View("~/Views/Authentication/Login/ResetPassword.cshtml");
            }

            var user = await _userManager.FindByIdAsync(userId.ToString());

            if (user == null)
            {
                ViewData["ErrorMessage"] = "Liên kết đặt lại mật khẩu không hợp lệ.";
                return View("~/Views/Authentication/Login/ResetPassword.cshtml");
            }

            var result = await _userManager.ResetPasswordAsync(user, token, password);

            if (result.Succeeded)
            {
                ViewData["SuccessMessage"] = "Đặt lại mật khẩu thành công. Bạn có thể đăng nhập bằng mật khẩu mới.";
                return View("~/Views/Authentication/Login/ResetPassword.cshtml");
            }

            ViewData["ErrorMessage"] = string.Join("\n", result.Errors.Select(error => error.Description));
            ViewData["UserId"] = userId;
            ViewData["Token"] = token;
            return View("~/Views/Authentication/Login/ResetPassword.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("Auth/Login")]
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

                return View("~/Views/Authentication/Login/Login.cshtml", model);
            }

            var phone = model.Phone.Trim();

            var user = await _userManager.Users.SingleOrDefaultAsync(u => u.PhoneNumber == phone);

            if (user == null)
            {
                ViewData["ErrorMessage"] = "Số điện thoại hoặc mật khẩu không đúng.";
                return View("~/Views/Authentication/Login/Login.cshtml", model);
            }

            Microsoft.AspNetCore.Identity.SignInResult result;

            try
            {
                result = await _signInManager.PasswordSignInAsync(
                    user,
                    model.Password,
                    model.RememberMe,
                    lockoutOnFailure: true);
            }
            catch (FormatException)
            {
                if (!IsLegacyPasswordMatch(user.PasswordHash, model.Password))
                {
                    var failedLegacyAttempt = await _userManager.AccessFailedAsync(user);
                    ViewData["ErrorMessage"] = failedLegacyAttempt.Succeeded &&
                        await _userManager.IsLockedOutAsync(user)
                        ? "Tài khoản của bạn tạm thời bị khóa. Vui lòng thử lại sau."
                        : "Số điện thoại hoặc mật khẩu không đúng.";

                    return View("~/Views/Authentication/Login/Login.cshtml", model);
                }

                user.SecurityStamp ??= Guid.NewGuid().ToString();
                user.ConcurrencyStamp ??= Guid.NewGuid().ToString();
                user.PasswordHash = _userManager.PasswordHasher.HashPassword(user, model.Password);

                var updateResult = await _userManager.UpdateAsync(user);

                if (!updateResult.Succeeded)
                {
                    ViewData["ErrorMessage"] = "Không thể cập nhật thông tin mật khẩu. Vui lòng thử lại sau.";
                    return View("~/Views/Authentication/Login/Login.cshtml", model);
                }

                result = await _signInManager.PasswordSignInAsync(
                    user,
                    model.Password,
                    model.RememberMe,
                    lockoutOnFailure: true);
            }

            if (result.Succeeded)
            {
                var roles = await _userManager.GetRolesAsync(user);

                if (roles.Contains("Customer"))
                {
                    return RedirectToAction("Index", "Customer");
                }

                if (roles.Contains("Admin"))
                {
                    return RedirectToAction("Index", "Admin");
                }

                if (roles.Contains("Staff"))
                {
                    return RedirectToAction("Index", "Staff");
                }

                await _signInManager.SignOutAsync();
                ViewData["ErrorMessage"] = "Tài khoản chưa được gán vai trò hợp lệ.";
            }
            else if (result.IsLockedOut)
            {
                ViewData["ErrorMessage"] = "Tài khoản của bạn tạm thời bị khóa. Vui lòng thử lại sau.";
            }
            else
            {
                ViewData["ErrorMessage"] = "Số điện thoại hoặc mật khẩu không đúng.";
            }

            return View("~/Views/Authentication/Login/Login.cshtml", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("Auth/Logout")]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(Index));
        }

        private static bool IsLegacyPasswordMatch(string? storedValue, string password)
        {
            if (string.IsNullOrEmpty(storedValue))
            {
                return false;
            }

            var storedBytes = Encoding.UTF8.GetBytes(storedValue);
            var suppliedBytes = Encoding.UTF8.GetBytes(password);

            return CryptographicOperations.FixedTimeEquals(storedBytes, suppliedBytes);
        }
    }
}
