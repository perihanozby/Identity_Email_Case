
using Identity_Email_Case.Entities;
using Identity_Email_Case.Enums;
using Identity_Email_Case.Services.Abstract;
using Identity_Email_Case.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Identity_Email_Case.Controllers
{
    [Authorize]
    public class MailboxController : Controller
    {
        private readonly IMessageService _messageService;

        private readonly UserManager<AppUser> _userManager;

        public MailboxController(
            IMessageService messageService,
            UserManager<AppUser> userManager)
        {
            _messageService = messageService;
            _userManager = userManager;
        }


        [HttpGet]
        public async Task<IActionResult> Inbox(
            string? searchTerm,
            string? filter = "all")
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            var model = await _messageService.GetInboxAsync(
                userId,
                searchTerm,
                filter);

            return View(model);
        }



        [HttpGet]
        public IActionResult Compose()
        {
            return View(new ComposeMessageViewModel());
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Compose(
            ComposeMessageViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var senderId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(senderId))
            {
                return Challenge();
            }

            var result = await _messageService
                .SendMessageAsync(senderId, model);

            switch (result)
            {
                case MessageSendResult.Success:

                    TempData["SuccessMessage"] =
                        "Your message has been sent successfully.";

                    return RedirectToAction(nameof(Inbox));

                case MessageSendResult.ReceiverNotFound:

                    ModelState.AddModelError(
                        nameof(model.ReceiverEmail),
                        "No registered user was found with this email address.");

                    break;

                case MessageSendResult.ReceiverNotVerified:

                    ModelState.AddModelError(
                        nameof(model.ReceiverEmail),
                        "The recipient has not verified their email address.");

                    break;

                case MessageSendResult.CannotSendToSelf:

                    ModelState.AddModelError(
                        nameof(model.ReceiverEmail),
                        "You cannot send a message to yourself.");

                    break;

                case MessageSendResult.SenderNotFound:

                    return Forbid();

                case MessageSendResult.InvalidMessage:

                    ModelState.AddModelError(
                        string.Empty,
                        "Please enter valid message information.");

                    break;

                default:

                    ModelState.AddModelError(
                        string.Empty,
                        "Your message could not be sent. Please try again.");

                    break;
            }

            return View(model);
        }



        [HttpGet]
        public async Task<IActionResult> Sent(
            string? searchTerm,
            string? filter = "all")
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            var model = await _messageService.GetSentMessagesAsync(
                userId,
                searchTerm,
                filter);

            return View(model);
        }

    }
}
