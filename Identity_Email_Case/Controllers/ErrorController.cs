using System.Diagnostics;
using Identity_Email_Case.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Identity_Email_Case.Controllers
{
    [AllowAnonymous]
    [IgnoreAntiforgeryToken]
    [ResponseCache(
        Duration = 0,
        Location = ResponseCacheLocation.None,
        NoStore = true)]
    public class ErrorController : Controller
    {
        private readonly ILogger<ErrorController> _logger;

        public ErrorController(
            ILogger<ErrorController> logger)
        {
            _logger = logger;
        }


        // ==========================================
        // HTTP STATUS CODE PAGES
        // ==========================================

        [Route("Error/StatusCode/{statusCode:int}")]
        public IActionResult StatusCodePage(int statusCode)
        {
            if (statusCode < 400 || statusCode > 599)
            {
                statusCode = 404;
            }

            return RenderErrorPage(statusCode);
        }


        // ==========================================
        // 401 - UNAUTHORIZED
        // ==========================================

        [Route("Error/Unauthorized")]
        public IActionResult UnauthorizedPage()
        {
            return RenderErrorPage(401);
        }


        // ==========================================
        // 403 - ACCESS DENIED
        // ==========================================

        [Route("Error/AccessDenied")]
        public IActionResult AccessDenied()
        {
            return RenderErrorPage(403);
        }


        // ==========================================
        // 404 - NOT FOUND
        // ==========================================

        [Route("Error/NotFound")]
        public IActionResult NotFoundPage()
        {
            return RenderErrorPage(404);
        }


        // ==========================================
        // 500 - INTERNAL SERVER ERROR
        // ==========================================

        [Route("Error/ServerError")]
        public IActionResult ServerError()
        {
            var exceptionFeature =
                HttpContext.Features
                    .Get<IExceptionHandlerPathFeature>();

            if (exceptionFeature?.Error != null)
            {
                _logger.LogError(
                    "Unhandled exception. " +
                    "RequestId: {RequestId}, " +
                    "ExceptionType: {ExceptionType}",

                    Activity.Current?.Id
                        ?? HttpContext.TraceIdentifier,

                    exceptionFeature.Error
                        .GetType().Name);
            }

            return RenderErrorPage(500);
        }


        // ==========================================
        // ERROR PAGE BUILDER
        // ==========================================

        private IActionResult RenderErrorPage(
            int statusCode)
        {
            Response.StatusCode = statusCode;

            Response.Headers["X-Robots-Tag"] =
                "noindex, nofollow";

            Response.Headers["X-Content-Type-Options"] =
                "nosniff";

            Response.Headers["Referrer-Policy"] =
                "no-referrer";


            var model = new ErrorPageViewModel
            {
                StatusCode = statusCode,

                RequestId =
                    Activity.Current?.Id
                    ?? HttpContext.TraceIdentifier,

                IsAuthenticated =
                    User.Identity?.IsAuthenticated
                    ?? false
            };


            switch (statusCode)
            {
                case 401:

                    model.Title =
                        "Sign in required";

                    model.Description =
                        "Please sign in to your Postiva " +
                        "account to access this page.";

                    model.Icon = "lock";

                    break;


                case 403:

                    model.Title =
                        "Access denied";

                    model.Description =
                        "You don't have permission " +
                        "to access this page or resource.";

                    model.Icon = "shield_lock";

                    break;


                case 404:

                    model.Title =
                        "Page not found";

                    model.Description =
                        "The page you're looking for " +
                        "couldn't be found. It may have " +
                        "been moved or removed.";

                    model.Icon = "search_off";

                    break;


                case 429:

                    model.Title =
                        "Too many requests";

                    model.Description =
                        "You've made too many requests. " +
                        "Please wait a moment before " +
                        "trying again.";

                    model.Icon = "hourglass_top";

                    break;


                case 500:

                    model.Title =
                        "Something went wrong";

                    model.Description =
                        "An unexpected error occurred. " +
                        "Please try again later.";

                    model.Icon = "cloud_off";

                    break;


                default:

                    model.Title =
                        "Something went wrong";

                    model.Description =
                        "We couldn't complete your request. " +
                        "Please try again later.";

                    model.Icon = "error";

                    break;
            }


            return View("Index", model);
        }
    }
}