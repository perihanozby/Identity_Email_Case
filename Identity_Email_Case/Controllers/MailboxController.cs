
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Identity_Email_Case.Controllers
{
    [Authorize]
    public class MailboxController : Controller
    {
        [HttpGet]
        public IActionResult Inbox()
        {
            return View();
        }
    }
}
