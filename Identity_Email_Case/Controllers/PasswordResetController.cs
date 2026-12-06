using Identity_Email_Case.Services.Abstract;
using Identity_Email_Case.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Identity_Email_Case.Controllers
{
    [AllowAnonymous]
    [ResponseCache(
        Duration = 0,
        Location = ResponseCacheLocation.None,
        NoStore = true)]
    public class PasswordResetController : Controller
    {
        private readonly IPasswordResetService
            _passwordResetService;

        public PasswordResetController(
            IPasswordResetService passwordResetService)
        {
            _passwordResetService = passwordResetService;
        }


        // ==========================================
        // FORGOT PASSWORD - GET
        // ==========================================

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            ApplySecurityHeaders();

            return View(new ForgotPasswordViewModel());
        }


        // ==========================================
        // FORGOT PASSWORD - POST
        // ==========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("ForgotPassword")]
        public async Task<IActionResult> ForgotPassword(
            ForgotPasswordViewModel model)
        {
            ApplySecurityHeaders();

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            await _passwordResetService
                .SendPasswordResetLinkAsync(model.Email);

            return RedirectToAction(nameof(CheckEmail));
        }


        // ==========================================
        // CHECK EMAIL
        // ==========================================

        [HttpGet]
        public IActionResult CheckEmail()
        {
            ApplySecurityHeaders();

            return View();
        }


        // ==========================================
        // RESET PASSWORD - GET
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> ResetPassword(
            string? userId,
            string? token)
        {
            ApplySecurityHeaders();

            if (string.IsNullOrWhiteSpace(userId) ||
                string.IsNullOrWhiteSpace(token))
            {
                return RedirectToAction(
                    nameof(InvalidLink));
            }

            var isValid = await _passwordResetService
                .ValidateResetTokenAsync(
                    userId,
                    token);

            if (!isValid)
            {
                return RedirectToAction(
                    nameof(InvalidLink));
            }

            var model = new ResetPasswordViewModel
            {
                UserId = userId,

                Token = token
            };

            return View(model);
        }


        // ==========================================
        // RESET PASSWORD - POST
        // ==========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("ResetPassword")]
        public async Task<IActionResult> ResetPassword(
            ResetPasswordViewModel model)
        {
            ApplySecurityHeaders();

            var isValid = await _passwordResetService
                .ValidateResetTokenAsync(
                    model.UserId,
                    model.Token);

            if (!isValid)
            {
                return RedirectToAction(
                    nameof(InvalidLink));
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _passwordResetService
                .ResetPasswordAsync(model);

            if (result.Succeeded)
            {
                TempData["PasswordResetCompleted"] = true;

                return RedirectToAction(nameof(Success));
            }

            foreach (var error in result.Errors)
            {
                if (error.Code == "InvalidToken")
                {
                    return RedirectToAction(
                        nameof(InvalidLink));
                }

                ModelState.AddModelError(
                    string.Empty,
                    error.Description);
            }

            return View(model);
        }


        // ==========================================
        // INVALID OR EXPIRED LINK
        // ==========================================

        [HttpGet]
        public IActionResult InvalidLink()
        {
            ApplySecurityHeaders();

            return View();
        }


        // ==========================================
        // PASSWORD RESET SUCCESS
        // ==========================================

        [HttpGet]
        public IActionResult Success()
        {
            ApplySecurityHeaders();

            if (TempData["PasswordResetCompleted"]
                is not true)
            {
                return RedirectToAction(
                    "SignIn",
                    "Login");
            }

            return View();
        }


        // ==========================================
        // SECURITY HEADERS
        // ==========================================

        private void ApplySecurityHeaders()
        {
            Response.Headers["Referrer-Policy"] =
                "no-referrer";

            Response.Headers["X-Content-Type-Options"] =
                "nosniff";

            Response.Headers["X-Frame-Options"] =
                "DENY";

            Response.Headers["X-Robots-Tag"] =
                "noindex, nofollow";
        }
    }
}