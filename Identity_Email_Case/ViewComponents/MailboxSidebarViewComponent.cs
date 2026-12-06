
using Identity_Email_Case.Context;
using Identity_Email_Case.Entities;
using Identity_Email_Case.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Identity_Email_Case.ViewComponents
{
    public class MailboxSidebarViewComponent : ViewComponent
    {
        private readonly EmailContext _context;

        private readonly UserManager<AppUser> _userManager;


        public MailboxSidebarViewComponent(
            EmailContext context,
            UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            // =====================================
            // 1. CURRENT USER
            // =====================================

            var user = await _userManager
                .GetUserAsync(HttpContext.User);

            if (user == null)
            {
                return Content(string.Empty);
            }

            var userId = user.Id;

            // =====================================
            // 2. USER MESSAGE STATES
            // =====================================

            var userMessages = _context.MessageUserStates

                .AsNoTracking()

                .Where(x =>
                    x.UserId == userId &&
                    (
                        x.Message.SenderId == userId ||
                        x.Message.ReceiverId == userId
                    ));

            // =====================================
            // 3. ACTIVE MESSAGES AND DRAFTS
            // =====================================

            var activeUserMessages = userMessages

                .Where(x =>
                    !x.IsDeleted &&
                    !x.IsPermanentlyDeleted);

            // Active sent and received messages

            var activeMessages = activeUserMessages

                .Where(x =>
                    !x.Message.IsDraft);

            // =====================================
            // 4. INBOX
            // =====================================

            var inboxMessages = activeMessages

                .Where(x =>
                    x.Message.ReceiverId == userId);

            // =====================================
            // 5. SENT
            // =====================================

            var sentMessages = activeMessages

                .Where(x =>
                    x.Message.SenderId == userId);

            // =====================================
            // 6. STARRED
            // =====================================

            var starredMessages = activeMessages

                .Where(x =>
                    x.IsStarred);

            // =====================================
            // 7. DRAFTS
            // =====================================

            var draftMessages = activeUserMessages

                .Where(x =>
                    x.Message.SenderId == userId &&
                    x.Message.IsDraft);

            // =====================================
            // 8. TRASH
            // =====================================

            var trashMessages = userMessages

                .Where(x =>
                    x.IsDeleted &&
                    !x.IsPermanentlyDeleted &&
                    !x.Message.IsDraft);

            // =====================================
            // 9. CATEGORY COUNTS
            // =====================================

            var activeMessageStateIds = activeMessages

                .Select(x =>
                    x.MessageUserStateId);

            var categories = await _context.Categories

                .AsNoTracking()

                .OrderBy(x => x.CategoryId)

                .Select(x => new CategoryItemViewModel
                {
                    CategoryId = x.CategoryId,

                    CategoryName = x.CategoryName,

                    Color = x.Color,

                    Count = _context.MessageCategories

                        .Count(mc =>

                            mc.CategoryId == x.CategoryId &&

                            mc.MessageUserState.UserId == userId &&

                            !mc.MessageUserState.IsDeleted &&

                            !mc.MessageUserState.IsPermanentlyDeleted &&

                            !mc.MessageUserState.Message.IsDraft &&

                            (
                                mc.MessageUserState.Message.SenderId == userId ||

                                mc.MessageUserState.Message.ReceiverId == userId
                            ))
                })

                .ToListAsync();

            // =====================================
            // 10. SIDEBAR VIEW MODEL
            // =====================================

            var model = new MailboxSidebarViewModel
            {
                // User Information

                FullName = $"{user.Name} {user.Surname}",

                Email = user.Email ?? string.Empty,

                ImageUrl = user.ImageUrl,

                // Inbox

                InboxCount = await inboxMessages
                    .CountAsync(),

                UnreadCount = await inboxMessages
                    .CountAsync(x => !x.IsRead),

                // Sent

                SentCount = await sentMessages
                    .CountAsync(),

                // Starred

                StarredCount = await starredMessages
                    .CountAsync(),

                // Drafts

                DraftCount = await draftMessages
                    .CountAsync(),

                // Trash

                TrashCount = await trashMessages
                    .CountAsync(),

                // Categories

                Categories = categories
            };

            // =====================================
            // 11. RETURN VIEW
            // =====================================

            return View(model);
        }
    }
}
