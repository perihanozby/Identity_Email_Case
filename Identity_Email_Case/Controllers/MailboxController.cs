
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
        private readonly IDraftService _draftService;
        private readonly UserManager<AppUser> _userManager;

        public MailboxController(
            IMessageService messageService,
            IDraftService draftService,
            UserManager<AppUser> userManager)
        {
            _messageService = messageService;
            _draftService = draftService;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Inbox(
            string? searchTerm,
            string? filter = "all",
            int? messageId = null)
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

            if (messageId.HasValue)
            {
                var detail = await _messageService
                    .GetMessageDetailAsync(userId, messageId.Value);

                if (detail == null || detail.IsSender)
                {
                    return NotFound();
                }

                model.SelectedMessageId = detail.MessageId;
                model.SelectedMessage = detail;
            }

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
            var senderId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(senderId))
            {
                return Challenge();
            }

            // Validate compose mode
            if (!Enum.IsDefined(typeof(ComposeMode), model.Mode))
            {
                return BadRequest();
            }

            if (model.Mode == ComposeMode.Draft)
            {
                if (!model.DraftId.HasValue ||
                    model.OriginalMessageId.HasValue)
                {
                    return BadRequest();
                }
            }
            else if (model.DraftId.HasValue)
            {
                return BadRequest();
            }

            // Validate original message
            if (model.Mode == ComposeMode.Reply ||
                model.Mode == ComposeMode.Forward)
            {
                if (!model.OriginalMessageId.HasValue)
                {
                    return BadRequest();
                }

                var originalMessage = await _messageService
                    .GetMessageDetailAsync(
                        senderId,
                        model.OriginalMessageId.Value);

                if (originalMessage == null)
                {
                    return NotFound();
                }

                // Reply recipient must be the original participant
                if (model.Mode == ComposeMode.Reply)
                {
                    var expectedEmail = originalMessage.IsSender
                        ? originalMessage.ReceiverEmail
                        : originalMessage.SenderEmail;

                    if (!string.Equals(
                        model.ReceiverEmail?.Trim(),
                        expectedEmail,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        model.ReceiverEmail = expectedEmail;

                        ModelState.Remove(
                            nameof(model.ReceiverEmail));

                        ModelState.AddModelError(
                            nameof(model.ReceiverEmail),
                            "The reply recipient cannot be changed.");
                    }
                }
            }
            else if (model.OriginalMessageId.HasValue)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = model.Mode == ComposeMode.Draft

    ? await _messageService.SendDraftAsync(
        senderId,
        model)

    : await _messageService.SendMessageAsync(
        senderId,
        model);

            switch (result)
            {
                case MessageSendResult.Success:

                    TempData["SuccessMessage"] = model.Mode switch
                    {
                        ComposeMode.Reply =>
                            "Your reply has been sent successfully.",

                        ComposeMode.Forward =>
                            "Your message has been forwarded successfully.",
                        ComposeMode.Draft =>
                            "Your draft has been sent successfully.",

                        _ =>
                            "Your message has been sent successfully."
                    };

                    return RedirectToAction(nameof(Sent));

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

                case MessageSendResult.DraftNotFound:

                    return NotFound();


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
     string? filter = "all",
     int? messageId = null)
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

            if (messageId.HasValue)
            {
                var detail = await _messageService
                    .GetMessageDetailAsync(userId, messageId.Value);

                if (detail == null || !detail.IsSender)
                {
                    return NotFound();
                }

                model.SelectedMessageId = detail.MessageId;
                model.SelectedMessage = detail;
            }

            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OpenMessage(
            int messageId,
            string? folder,
            string? searchTerm,
            string? filter)
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            var detail = await _messageService
                .GetMessageDetailAsync(
                    userId,
                    messageId);

            if (detail == null)
            {
                return NotFound();
            }

            var actionName = ResolveMailboxAction(
                folder,
                detail);

            if (actionName == nameof(Starred) &&
                !detail.IsStarred)
            {
                return NotFound();
            }

            if (!detail.IsRead)
            {
                var updated = await _messageService
                    .SetReadStatusAsync(
                        userId,
                        messageId,
                        true);

                if (!updated)
                {
                    return NotFound();
                }
            }

            return RedirectToAction(
                actionName,
                new
                {
                    messageId,
                    searchTerm,
                    filter
                });
        }




        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetReadStatus(
            int messageId,
            bool isRead,
            string? folder,
            string? searchTerm,
            string? filter)
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            var detail = await _messageService
                .GetMessageDetailAsync(
                    userId,
                    messageId);

            if (detail == null)
            {
                return NotFound();
            }

            var actionName = ResolveMailboxAction(
                folder,
                detail);

            if (actionName == nameof(Starred) &&
                !detail.IsStarred)
            {
                return NotFound();
            }

            var updated = await _messageService
                .SetReadStatusAsync(
                    userId,
                    messageId,
                    isRead);

            if (!updated)
            {
                return NotFound();
            }

            TempData["SuccessMessage"] = isRead

                ? "Message marked as read."

                : "Message marked as unread.";

            return RedirectToAction(
                actionName,
                new
                {
                    messageId,
                    searchTerm,
                    filter
                });
        }



        [HttpGet]
        public async Task<IActionResult> Reply(int messageId)
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            var model = await _messageService
                .PrepareReplyAsync(userId, messageId);

            if (model == null)
            {
                return NotFound();
            }

            return View("Compose", model);
        }

        [HttpGet]
        public async Task<IActionResult> Forward(int messageId)
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            var model = await _messageService
                .PrepareForwardAsync(userId, messageId);

            if (model == null)
            {
                return NotFound();
            }

            return View("Compose", model);
        }


        [HttpGet]
        public async Task<IActionResult> Drafts(
            string? searchTerm)
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            var model = await _draftService.GetDraftsAsync(
                userId,
                searchTerm);

            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveDraft(
            SaveDraftViewModel model)
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            if (!ModelState.IsValid)
            {
                var composeModel = new ComposeMessageViewModel
                {
                    DraftId = model.DraftId,
                    ReceiverEmail = model.ReceiverEmail ?? "",
                    Subject = model.Subject ?? "",
                    Body = model.Body ?? "",

                    Mode = model.DraftId.HasValue
                        ? ComposeMode.Draft
                        : ComposeMode.New
                };

                return View("Compose", composeModel);
            }

            var draftId = await _draftService.SaveDraftAsync(
                userId,
                model);

            if (!draftId.HasValue)
            {
                return NotFound();
            }

            TempData["SuccessMessage"] =
                model.DraftId.HasValue
                    ? "Your draft has been updated successfully."
                    : "Your draft has been saved successfully.";

            return RedirectToAction(
                nameof(EditDraft),
                new { draftId = draftId.Value });
        }



        [HttpGet]
        public async Task<IActionResult> EditDraft(int draftId)
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            var draft = await _draftService.GetDraftAsync(
                userId,
                draftId);

            if (draft == null)
            {
                return NotFound();
            }

            var model = new ComposeMessageViewModel
            {
                DraftId = draft.DraftId,

                ReceiverEmail = draft.ReceiverEmail
                    ?? string.Empty,

                Subject = draft.Subject
                    ?? string.Empty,

                Body = draft.Body
                    ?? string.Empty,

                Mode = ComposeMode.Draft
            };

            return View("Compose", model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteDraft(int draftId)
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            var deleted = await _draftService.DeleteDraftAsync(
                userId,
                draftId);

            if (!deleted)
            {
                return NotFound();
            }

            TempData["SuccessMessage"] =
                "Your draft has been discarded.";

            return RedirectToAction(nameof(Drafts));
        }


        [HttpGet]
        public async Task<IActionResult> Starred(
            string? searchTerm,
            string? filter = "all",
            int? messageId = null)
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            var model = await _messageService
                .GetStarredMessagesAsync(
                    userId,
                    searchTerm,
                    filter);

            if (messageId.HasValue)
            {
                var detail = await _messageService
                    .GetMessageDetailAsync(
                        userId,
                        messageId.Value);

                if (detail == null || !detail.IsStarred)
                {
                    return NotFound();
                }

                model.SelectedMessageId = detail.MessageId;

                model.SelectedMessage = detail;
            }

            return View(model);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetStarredStatus(
            int messageId,
            bool isStarred,
            string? folder,
            string? searchTerm,
            string? filter,
            int? selectedMessageId = null)
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            var detail = await _messageService
                .GetMessageDetailAsync(
                    userId,
                    messageId);

            if (detail == null)
            {
                return NotFound();
            }

            var updated = await _messageService
                .SetStarredStatusAsync(
                    userId,
                    messageId,
                    isStarred);

            if (!updated)
            {
                return NotFound();
            }

            var actionName = ResolveMailboxAction(
                folder,
                detail);

            // Yıldızı kaldırılan mesaj Starred klasöründen çıkar.

            if (actionName == nameof(Starred) &&
                !isStarred &&
                selectedMessageId == messageId)
            {
                selectedMessageId = null;
            }

            TempData["SuccessMessage"] = isStarred

                ? "Message added to starred."

                : "Message removed from starred.";

            return RedirectToAction(
                actionName,
                new
                {
                    messageId = selectedMessageId,
                    searchTerm,
                    filter
                });
        }



        private string ResolveMailboxAction(
            string? folder,
            MessageDetailViewModel detail)
        {
            if (string.Equals(
                    folder,
                    "Starred",
                    StringComparison.OrdinalIgnoreCase))
            {
                return nameof(Starred);
            }

            return detail.IsSender

                ? nameof(Sent)

                : nameof(Inbox);
        }



        [HttpGet]
        public async Task<IActionResult> Trash(
            string? searchTerm,
            int? messageId = null)
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            var model = await _messageService
                .GetTrashMessagesAsync(
                    userId,
                    searchTerm);

            if (messageId.HasValue)
            {
                var detail = await _messageService
                    .GetTrashMessageDetailAsync(
                        userId,
                        messageId.Value);

                if (detail == null)
                {
                    return NotFound();
                }

                model.SelectedMessageId = detail.MessageId;

                model.SelectedMessage = detail;
            }

            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MoveToTrash(
            int messageId,
            string? folder,
            string? searchTerm,
            string? filter)
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            var detail = await _messageService
                .GetMessageDetailAsync(
                    userId,
                    messageId);

            if (detail == null)
            {
                return NotFound();
            }

            var actionName = ResolveMailboxAction(
                folder,
                detail);

            var deleted = await _messageService
                .MoveToTrashAsync(
                    userId,
                    messageId);

            if (!deleted)
            {
                return NotFound();
            }

            TempData["SuccessMessage"] =
                "Message moved to trash.";

            return RedirectToAction(
                actionName,
                new
                {
                    searchTerm,
                    filter
                });
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RestoreMessage(
            int messageId,
            string? searchTerm)
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            var restored = await _messageService
                .RestoreMessageAsync(
                    userId,
                    messageId);

            if (!restored)
            {
                return NotFound();
            }

            TempData["SuccessMessage"] =
                "Message restored successfully.";

            return RedirectToAction(
                nameof(Trash),
                new
                {
                    searchTerm
                });
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PermanentlyDeleteMessage(
            int messageId,
            string? searchTerm)
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            var deleted = await _messageService
                .PermanentlyDeleteMessageAsync(
                    userId,
                    messageId);

            if (!deleted)
            {
                return NotFound();
            }

            TempData["SuccessMessage"] =
                "Message permanently deleted.";

            return RedirectToAction(
                nameof(Trash),
                new
                {
                    searchTerm
                });
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EmptyTrash()
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            var deletedCount = await _messageService
                .EmptyTrashAsync(userId);

            TempData["SuccessMessage"] = deletedCount switch
            {
                0 => "Your trash is already empty.",

                1 => "1 message permanently deleted.",

                _ => $"{deletedCount} messages permanently deleted."
            };

            return RedirectToAction(nameof(Trash));
        }


    }
}
