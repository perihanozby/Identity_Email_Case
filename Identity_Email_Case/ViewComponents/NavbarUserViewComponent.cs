using Identity_Email_Case.Entities;
using Identity_Email_Case.Services.Abstract;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Identity_Email_Case.ViewComponents
{
    public class NavbarUserViewComponent : ViewComponent
    {
        private readonly IProfileService _profileService;

        private readonly UserManager<AppUser> _userManager;

        public NavbarUserViewComponent(
            IProfileService profileService,
            UserManager<AppUser> userManager)
        {
            _profileService = profileService;

            _userManager = userManager;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var userId = _userManager.GetUserId(
                HttpContext.User);

            if (string.IsNullOrEmpty(userId))
            {
                return Content(string.Empty);
            }

            var model = await _profileService
                .GetNavbarUserAsync(userId);

            if (model == null)
            {
                return Content(string.Empty);
            }

            return View(model);
        }
    }
}