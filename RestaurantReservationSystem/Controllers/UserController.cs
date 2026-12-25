using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantReservationSystem.Models;
using RestaurantReservationSystem.ViewModels;

namespace RestaurantReservationSystem.Controllers
{
    [Authorize]
    public class UserController : Controller
    {
        private readonly UserManager<User> _userManager;

        public UserController(UserManager<User> userManager)
        {
            _userManager = userManager;
        }

        [HttpGet]
        [Route("User/MyProfile")]
        public async Task<IActionResult> MyProfile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            return View("~/Views/User/MyProfile.cshtml", CreateViewModel(user));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("User/UpdateProfile")]
        public async Task<IActionResult> UpdateProfile(MyProfileViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            if (ModelState.IsValid)
            {
                var normalizedPhone = model.PhoneNumber.Trim();
                var normalizedEmail = _userManager.NormalizeEmail(model.Email.Trim());

                if (await _userManager.Users.AnyAsync(existing =>
                    existing.Id != user.Id && existing.PhoneNumber == normalizedPhone))
                {
                    ModelState.AddModelError(nameof(model.PhoneNumber), "Số điện thoại này đã được tài khoản khác sử dụng.");
                }

                if (await _userManager.Users.AnyAsync(existing =>
                    existing.Id != user.Id && existing.NormalizedEmail == normalizedEmail))
                {
                    ModelState.AddModelError(nameof(model.Email), "Email này đã được tài khoản khác sử dụng.");
                }

                if (!ModelState.IsValid)
                {
                    ViewData["EditMode"] = true;
                    ViewData["ErrorMessage"] = "Vui lòng kiểm tra lại thông tin đã nhập.";
                    return View("~/Views/User/MyProfile.cshtml", model);
                }

                user.PhoneNumber = normalizedPhone;
                user.UserName = model.UserName.Trim();
                user.Name = model.Name.Trim();
                user.Email = model.Email.Trim();

                var result = await _userManager.UpdateAsync(user);
                if (result.Succeeded)
                {
                    TempData["SuccessMessage"] = "Cập nhật thông tin thành công.";
                    return RedirectToAction(nameof(MyProfile));
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            ViewData["EditMode"] = true;
            ViewData["ErrorMessage"] = "Không thể cập nhật thông tin. Vui lòng kiểm tra lại.";
            return View("~/Views/User/MyProfile.cshtml", model);
        }

        [HttpGet]
        [Route("User/ChangePassword")]
        public async Task<IActionResult> ChangePassword()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            ViewData["ProfileName"] = user.Name;
            return View("~/Views/User/ChangePassword.cshtml", new ChangePasswordViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("User/ChangePassword")]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            if (ModelState.IsValid)
            {
                if (string.IsNullOrWhiteSpace(user.SecurityStamp))
                {
                    user.SecurityStamp = Guid.NewGuid().ToString();
                    user.ConcurrencyStamp ??= Guid.NewGuid().ToString();

                    var updateUserResult = await _userManager.UpdateAsync(user);
                    if (!updateUserResult.Succeeded)
                    {
                        foreach (var error in updateUserResult.Errors)
                        {
                            ModelState.AddModelError(string.Empty, error.Description);
                        }
                    }
                }

                if (ModelState.IsValid)
                {
                    var result = await _userManager.ChangePasswordAsync(
                        user,
                        model.CurrentPassword,
                        model.NewPassword);

                    if (result.Succeeded)
                    {
                        TempData["SuccessMessage"] = "Đổi mật khẩu thành công.";
                        return RedirectToAction(nameof(MyProfile));
                    }

                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                }
            }

            ViewData["ProfileName"] = user.Name;
            ViewData["ErrorMessage"] = "Không thể đổi mật khẩu. Vui lòng kiểm tra lại thông tin.";
            return View("~/Views/User/ChangePassword.cshtml", model);
        }

        private static MyProfileViewModel CreateViewModel(User user)
        {
            return new MyProfileViewModel
            {
                PhoneNumber = user.PhoneNumber ?? string.Empty,
                UserName = user.UserName ?? string.Empty,
                Name = user.Name,
                Email = user.Email ?? string.Empty
            };
        }
    }
}
