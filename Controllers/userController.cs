using FirstMLMMVC.Interfaces;
using FirstMLMMVC.Services;
using FirstMLMMVC.ViewModel;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Principal;
using System.IO;
using System.Data;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FirstMLMMVC.Controllers
{
    public class userController : Controller
    {
        private readonly IUserServices _userServices;
        public userController(IUserServices userServices)
        {
            _userServices = userServices;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            var regNoValue = User.FindFirst("RegNo")?.Value;
            if (string.IsNullOrEmpty(regNoValue))
            {
                return RedirectToAction("Login", "Home");
            }
            long regNo = Convert.ToInt64(regNoValue);
            var model = await _userServices.GetDashboardAsync(regNo);

            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Profile()
        {
            var regNoValue = User.FindFirst("RegNo")?.Value;
            if (string.IsNullOrEmpty(regNoValue))
            {
                return RedirectToAction("Login", "Home");
            }
            long regNo = Convert.ToInt64(regNoValue);
            var model = await _userServices.GetProfileAsync(regNo);

            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public IActionResult ChangeProfilepic(ProfileVM pvm)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Somthing went wrong please try after some time";
                return View(pvm);
            }
            if (pvm.ProfilePhoto != null && pvm.ProfilePhoto.Length > 0)
            {
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };

                var extension = Path.GetExtension(pvm.ProfilePhoto.FileName)
                                    .ToLowerInvariant();

                if (!allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError("ProfilePhoto",
                        "Only JPG, JPEG, PNG and WEBP files are allowed.");

                    return View(pvm);
                }

                if (pvm.ProfilePhoto.Length > 2 * 1024 * 1024)
                {
                    ModelState.AddModelError("ProfilePhoto",
                        "Maximum file size is 2 MB.");

                    return View(pvm);
                }

                var fileName = Guid.NewGuid().ToString() + extension;

                var uploadFolder = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot",
                    "uploads",
                    "profile"
                );

                if (!Directory.Exists(uploadFolder))
                    Directory.CreateDirectory(uploadFolder);

                var filePath = Path.Combine(uploadFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                     pvm.ProfilePhoto.CopyToAsync(stream);
                }

                pvm.profilepic = "/uploads/profile/" + fileName;
            }

             _userServices.UpdateProfileImageAsync(
                pvm.RegNo,
                pvm.profilepic
            );

            TempData["Success"] = "Profile picture updated successfully.";

            return RedirectToAction(nameof(Profile));
        }
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("MyCookieAuth");
            return RedirectToAction("Login", "Home");
        }
    }
}
