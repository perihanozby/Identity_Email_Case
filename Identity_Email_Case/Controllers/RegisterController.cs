
using Identity_Email_Case.Entities;
using Identity_Email_Case.Services.Abstract;
using Identity_Email_Case.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Identity_Email_Case.Controllers
{
    [AllowAnonymous]
    public class RegisterController : Controller
    {
        private readonly UserManager<AppUser> _userManager;

        private readonly IEmailVerificationService
            _emailVerificationService;

        public RegisterController(
            UserManager<AppUser> userManager,
            IEmailVerificationService emailVerificationService)
        {
            _userManager = userManager;

            _emailVerificationService =
                emailVerificationService;
        }

        [HttpGet]
        public IActionResult SignUp()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SignUp(
            RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = new AppUser
            {
                Name = model.Name.Trim(),
                Surname = model.Surname.Trim(),
                UserName = model.UserName.Trim(),
                Email = model.Email.Trim(),
                EmailConfirmed = false
            };

            var result = await _userManager.CreateAsync(
                user, model.Password);


            if (result.Succeeded)
            {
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
                        "Your account was created, but the email could not be sent. Please request a new code.";
                }

                return RedirectToAction(
                    "Index",
                    "Verification");
            }


            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(
                    string.Empty,
                    error.Description);
            }

            return View(model);
        }
    }
}
