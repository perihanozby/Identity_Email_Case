using Identity_Email_Case.Entities;
using Identity_Email_Case.Services.Abstract;
using Identity_Email_Case.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Identity_Email_Case.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly IProfileService _profileService;

        private readonly IProfileImageService _imageService;

        private readonly UserManager<AppUser> _userManager;

        private readonly SignInManager<AppUser> _signInManager;

        public ProfileController(
            IProfileService profileService,
            IProfileImageService imageService,
            UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager)
        {
            _profileService = profileService;

            _imageService = imageService;

            _userManager = userManager;

            _signInManager = signInManager;
        }


        // ==========================================
        // PROFILE PAGE
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            var model = await _profileService
                .GetProfileAsync(userId);

            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }


        // ==========================================
        // UPDATE PERSONAL INFORMATION
        // ==========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile(
            [Bind(Prefix = "Profile")]
            UpdateProfileViewModel model)
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            if (!ModelState.IsValid)
            {
                return await ReturnProfileViewAsync(
                    userId,
                    model);
            }

            var result = await _profileService
                .UpdateProfileAsync(userId, model);

            if (!result.Succeeded)
            {
                AddIdentityErrors(result);

                return await ReturnProfileViewAsync(
                    userId,
                    model);
            }

            var user = await _userManager
                .FindByIdAsync(userId);

            if (user != null)
            {
                await _signInManager
                    .RefreshSignInAsync(user);
            }

            TempData["SuccessMessage"] =
                "Your profile has been updated successfully.";

            return RedirectToAction(nameof(Index));
        }


        // ==========================================
        // UPLOAD PROFILE PHOTO
        // ==========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(3 * 1024 * 1024)]
        [RequestFormLimits(
            MultipartBodyLengthLimit = 3 * 1024 * 1024)]
        public async Task<IActionResult> UploadPhoto(
            IFormFile? photo,
            CancellationToken cancellationToken)
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            var profile = await _profileService
                .GetProfileAsync(userId);

            if (profile == null)
            {
                return NotFound();
            }

            var oldImageUrl = profile.ImageUrl;

            var uploadResult = await _imageService
                .UploadAsync(photo, cancellationToken);

            if (!uploadResult.Succeeded ||
                string.IsNullOrWhiteSpace(
                    uploadResult.ImageUrl))
            {
                TempData["ErrorMessage"] =
                    uploadResult.ErrorMessage
                    ?? "Unable to upload profile photo.";

                return RedirectToAction(nameof(Index));
            }

            IdentityResult updateResult;

            try
            {
                updateResult = await _profileService
                    .UpdateProfileImageAsync(
                        userId,
                        uploadResult.ImageUrl);
            }
            catch
            {
                // Database outcome may be uncertain.
                // Do not delete a potentially referenced image.

                TempData["ErrorMessage"] =
                    "Unable to confirm the profile photo update.";

                return RedirectToAction(nameof(Index));
            }

            if (!updateResult.Succeeded)
            {
                _imageService.DeleteImage(
                    uploadResult.ImageUrl);

                TempData["ErrorMessage"] =
                    "Unable to update your profile photo.";

                return RedirectToAction(nameof(Index));
            }

            // Delete old photo only after database success

            _imageService.DeleteImage(oldImageUrl);

            TempData["SuccessMessage"] =
                "Profile photo updated successfully.";

            return RedirectToAction(nameof(Index));
        }


        // ==========================================
        // REMOVE PROFILE PHOTO
        // ==========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemovePhoto()
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            var profile = await _profileService
                .GetProfileAsync(userId);

            if (profile == null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(
                profile.ImageUrl))
            {
                return RedirectToAction(nameof(Index));
            }

            var result = await _profileService
                .UpdateProfileImageAsync(
                    userId,
                    null);

            if (!result.Succeeded)
            {
                TempData["ErrorMessage"] =
                    "Unable to remove your profile photo.";

                return RedirectToAction(nameof(Index));
            }

            _imageService.DeleteImage(
                profile.ImageUrl);

            TempData["SuccessMessage"] =
                "Profile photo removed successfully.";

            return RedirectToAction(nameof(Index));
        }


        // ==========================================
        // CHANGE PASSWORD
        // ==========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("ProfilePasswordChange")]
        public async Task<IActionResult> ChangePassword(
            [Bind(Prefix = "Password")]
            ChangePasswordViewModel model)
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            if (!ModelState.IsValid)
            {
                ClearPasswordValues();

                return await ReturnProfileViewAsync(
                    userId);
            }

            var result = await _profileService
                .ChangePasswordAsync(userId, model);

            if (!result.Succeeded)
            {
                AddIdentityErrors(result);

                ClearPasswordValues();

                return await ReturnProfileViewAsync(
                    userId);
            }

            var user = await _userManager
                .FindByIdAsync(userId);

            if (user == null)
            {
                await _signInManager.SignOutAsync();

                return RedirectToAction(
                    "SignIn",
                    "Login");
            }

            await _signInManager
                .RefreshSignInAsync(user);

            TempData["SuccessMessage"] =
                "Your password has been changed successfully.";

            return RedirectToAction(nameof(Index));
        }


        // ==========================================
        // HELPER METHODS
        // ==========================================

        private async Task<IActionResult>
            ReturnProfileViewAsync(
                string userId,
                UpdateProfileViewModel? submittedProfile = null)
        {
            var pageModel = await _profileService
                .GetProfileAsync(userId);

            if (pageModel == null)
            {
                return NotFound();
            }

            if (submittedProfile != null)
            {
                pageModel.Profile = submittedProfile;
            }

            pageModel.Password =
                new ChangePasswordViewModel();

            return View("Index", pageModel);
        }

        private void AddIdentityErrors(
            IdentityResult result)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(
                    string.Empty,
                    error.Description);
            }
        }

        private void ClearPasswordValues()
        {
            var keys = new[]
            {
                "Password.CurrentPassword",
                "Password.NewPassword",
                "Password.ConfirmPassword"
            };

            foreach (var key in keys)
            {
                if (ModelState.TryGetValue(
                    key,
                    out var entry))
                {
                    entry.RawValue = null;

                    entry.AttemptedValue = null;
                }
            }
        }
    }
}