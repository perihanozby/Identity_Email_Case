
using Identity_Email_Case.Entities;
using Identity_Email_Case.Services.Abstract;
using Identity_Email_Case.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Identity_Email_Case.Controllers
{
    public class LoginController : Controller
    {
        private readonly UserManager<AppUser> _userManager;

        private readonly SignInManager<AppUser> _signInManager;

        private readonly IEmailVerificationService
            _emailVerificationService;

        public LoginController(
            UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager,
            IEmailVerificationService emailVerificationService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailVerificationService =
                emailVerificationService;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult SignIn()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Inbox", "Mailbox");
            }

            return View(new LoginViewModel());
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SignIn(
            LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var loginValue = model.EmailOrUserName.Trim();

            var user = await _userManager
                .FindByNameAsync(loginValue);

            if (user == null)
            {
                user = await _userManager
                    .FindByEmailAsync(loginValue);
            }

            if (user == null)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Invalid email, username or password.");

                return View(model);
            }

            if (await _userManager.IsLockedOutAsync(user))
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Your account is temporarily locked. Please try again later.");

                return View(model);
            }

            // Unconfirmed email handling
            if (!user.EmailConfirmed)
            {
                var passwordValid =
                    await _userManager.CheckPasswordAsync(
                        user, model.Password);

                if (!passwordValid)
                {
                    await _userManager.AccessFailedAsync(user);

                    ModelState.AddModelError(
                        string.Empty,
                        "Invalid email, username or password.");

                    return View(model);
                }

                var resetResult = await _userManager
                    .ResetAccessFailedCountAsync(user);

                if (!resetResult.Succeeded)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "Unable to continue. Please try again.");

                    return View(model);
                }

                HttpContext.Session.SetString(
                    "PendingVerificationUserId",
                    user.Id);

                var emailSent =
                    await _emailVerificationService
                        .SendVerificationCodeAsync(user);

                if (emailSent)
                {
                    TempData["SuccessMessage"] =
                        "A verification code has been sent to your email.";
                }
                else
                {
                    TempData["WarningMessage"] =
                        "Use your existing code or request a new one.";
                }

                return RedirectToAction(
                    "Index", "Verification");
            }

            var result =
                await _signInManager.PasswordSignInAsync(
                    user,
                    model.Password,
                    model.RememberMe,
                    lockoutOnFailure: true);

            if (result.Succeeded)
            {
                HttpContext.Session.Remove(
                    "PendingVerificationUserId");

                return RedirectToAction("Inbox", "Mailbox");
            }

            if (result.IsLockedOut)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Your account is temporarily locked. Please try again later.");

                return View(model);
            }

            if (result.RequiresTwoFactor)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Additional authentication is required.");

                return View(model);
            }

            ModelState.AddModelError(
                string.Empty,
                "Invalid email, username or password.");

            return View(model);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();

            HttpContext.Session.Clear();

            return RedirectToAction(nameof(SignIn));
        }
    }
}
