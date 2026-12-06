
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
            // Get current user

            var user = await _userManager
                .GetUserAsync(HttpContext.User);

            if (user == null)
            {
                return Content(string.Empty);
            }

            var userId = user.Id;

            // User message states

            var userMessages = _context.MessageUserStates
                .AsNoTracking()
                .Where(x =>
                    x.UserId == userId &&
                    (
                        x.Message.SenderId == userId ||
                        x.Message.ReceiverId == userId
                    ));

            // Active messages and drafts

            var activeUserMessages = userMessages
                .Where(x =>
                    !x.IsDeleted &&
                    !x.IsPermanentlyDeleted);

            // Active sent and received messages

            var activeMessages = activeUserMessages
                .Where(x => !x.Message.IsDraft);

            // Inbox messages

            var inboxMessages = activeMessages
                .Where(x =>
                    x.Message.ReceiverId == userId);

            // Sent messages

            var sentMessages = activeMessages
                .Where(x =>
                    x.Message.SenderId == userId);

            // Starred messages

            var starredMessages = activeMessages
                .Where(x => x.IsStarred);

            // Draft messages

            var draftMessages = activeUserMessages
                .Where(x =>
                    x.Message.SenderId == userId &&
                    x.Message.IsDraft);

            // Trash messages

            var trashMessages = userMessages
                .Where(x =>
                    x.IsDeleted &&
                    !x.IsPermanentlyDeleted &&
                    !x.Message.IsDraft);

            // Sidebar ViewModel

            var model = new MailboxSidebarViewModel
            {
                FullName = $"{user.Name} {user.Surname}",

                Email = user.Email ?? string.Empty,

                ImageUrl = user.ImageUrl,

                InboxCount = await inboxMessages
                    .CountAsync(),

                UnreadCount = await inboxMessages
                    .CountAsync(x => !x.IsRead),

                SentCount = await sentMessages
                    .CountAsync(),

                StarredCount = await starredMessages
                    .CountAsync(),

                DraftCount = await draftMessages
                    .CountAsync(),

                TrashCount = await trashMessages
                    .CountAsync(),

                Categories = await _context.Categories
                    .AsNoTracking()
                    .OrderBy(x => x.CategoryId)
                    .Select(category => new CategoryItemViewModel
                    {
                        CategoryId = category.CategoryId,

                        CategoryName = category.CategoryName,

                        Color = category.Color,

                        MessageCount = _context.MessageCategories
                            .Count(mc =>
                                mc.CategoryId == category.CategoryId &&

                                mc.MessageUserState.UserId == userId &&

                                !mc.MessageUserState.IsDeleted &&

                                !mc.MessageUserState.IsPermanentlyDeleted &&

                                !mc.MessageUserState.Message.IsDraft &&

                                (
                                    mc.MessageUserState.Message.SenderId == userId ||

                                    mc.MessageUserState.Message.ReceiverId == userId
                                ))
                    })
                    .ToListAsync()
            };

            return View(model);
        }
    }
}
