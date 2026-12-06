using Identity_Email_Case.Entities;
using Identity_Email_Case.Services.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Identity_Email_Case.Controllers
{
    [Authorize]

    [ResponseCache(
        Duration = 0,
        Location = ResponseCacheLocation.None,
        NoStore = true)]

    public class AnalyticsController : Controller
    {
        private readonly IAnalyticsService
            _analyticsService;

        private readonly UserManager<AppUser>
            _userManager;


        public AnalyticsController(
            IAnalyticsService analyticsService,

            UserManager<AppUser> userManager)
        {
            _analyticsService =
                analyticsService;

            _userManager =
                userManager;
        }


        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId =
                _userManager.GetUserId(User);

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Challenge();
            }

            var model = await _analyticsService
                .GetDashboardAsync(userId);

            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }
    }
}