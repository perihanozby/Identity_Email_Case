
using Identity_Email_Case.Entities;
using Identity_Email_Case.Enums;
using Identity_Email_Case.Services.Abstract;
using Identity_Email_Case.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Identity_Email_Case.Controllers
{
    [AllowAnonymous]
    public class VerificationController : Controller
    {
        private readonly UserManager<AppUser> _userManager;

        private readonly IEmailVerificationService
            _emailVerificationService;

        private const string SessionKey =
            "PendingVerificationUserId";

        public VerificationController(
            UserManager<AppUser> userManager,
            IEmailVerificationService emailVerificationService)
        {
            _userManager = userManager;

            _emailVerificationService =
                emailVerificationService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId =
                HttpContext.Session.GetString(SessionKey);

            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("SignIn", "Login");
            }

            var user =
                await _userManager.FindByIdAsync(userId);

            if (user == null || user.EmailConfirmed)
            {
                HttpContext.Session.Remove(SessionKey);

                return RedirectToAction("SignIn", "Login");
            }

            ViewBag.Email = MaskEmail(user.Email);

            return View(new VerificationViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(
            VerificationViewModel model)
        {
            var userId =
                HttpContext.Session.GetString(SessionKey);

            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("SignIn", "Login");
            }

            var user =
                await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                HttpContext.Session.Remove(SessionKey);

                return RedirectToAction("SignIn", "Login");
            }

            ViewBag.Email = MaskEmail(user.Email);

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result =
                await _emailVerificationService
                    .VerifyCodeAsync(userId, model.Code);

            switch (result)
            {
                case EmailVerificationResult.Success:

                    HttpContext.Session.Remove(SessionKey);

                    TempData["SuccessMessage"] =
                        "Email verified successfully. You can now sign in.";

                    return RedirectToAction("SignIn", "Login");

                case EmailVerificationResult.AlreadyVerified:

                    HttpContext.Session.Remove(SessionKey);

                    return RedirectToAction("SignIn", "Login");

                case EmailVerificationResult.UserNotFound:

                    HttpContext.Session.Remove(SessionKey);

                    return RedirectToAction("SignIn", "Login");

                case EmailVerificationResult.CodeNotFound:

                    ModelState.AddModelError(
                        string.Empty,
                        "No verification code found. Request a new code.");

                    break;

                case EmailVerificationResult.CodeExpired:

                    ModelState.AddModelError(
                        string.Empty,
                        "Your code has expired. Request a new code.");

                    break;

                case EmailVerificationResult.CodeAlreadyUsed:

                    ModelState.AddModelError(
                        string.Empty,
                        "This code is no longer valid.");

                    break;

                case EmailVerificationResult.InvalidCode:

                    ModelState.AddModelError(
                        nameof(model.Code),
                        "Invalid verification code.");

                    break;

                case EmailVerificationResult.MaxAttemptsExceeded:

                    ModelState.AddModelError(
                        string.Empty,
                        "Maximum attempts exceeded. Request a new code.");

                    break;

                default:

                    ModelState.AddModelError(
                        string.Empty,
                        "Verification failed. Please try again.");

                    break;
            }

            ModelState.Remove(nameof(model.Code));

            if (result == EmailVerificationResult.InvalidCode)
            {
                ModelState.AddModelError(
                    nameof(model.Code),
                    "Invalid verification code.");
            }

            model.Code = string.Empty;

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResendCode()
        {
            var userId =
                HttpContext.Session.GetString(SessionKey);

            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("SignIn", "Login");
            }

            var user =
                await _userManager.FindByIdAsync(userId);

            if (user == null || user.EmailConfirmed)
            {
                HttpContext.Session.Remove(SessionKey);

                return RedirectToAction("SignIn", "Login");
            }

            var result =
                await _emailVerificationService
                    .SendVerificationCodeAsync(user);

            if (result)
            {
                TempData["SuccessMessage"] =
                    "A new verification code has been sent.";
            }
            else
            {
                TempData["WarningMessage"] =
                    "Unable to send a new code. Please wait at least 60 seconds and try again.";
            }

            return RedirectToAction(nameof(Index));
        }

        private static string MaskEmail(string? email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return string.Empty;
            }

            var parts = email.Split('@');

            if (parts.Length != 2 || parts[0].Length == 0)
            {
                return "***";
            }

            var visibleLength = Math.Min(2, parts[0].Length);

            return parts[0][..visibleLength]
                + "***@"
                + parts[1];
        }
    }
}
