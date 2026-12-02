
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
            var user = await _userManager
                .GetUserAsync(HttpContext.User);

            if (user == null)
            {
                return Content(string.Empty);
            }

            var userId = user.Id;

            var activeMessages = _context.MessageUserStates
                .AsNoTracking()
                .Where(x =>
                    x.UserId == userId &&
                    !x.IsDeleted &&
                    !x.IsPermanentlyDeleted &&
                    !x.Message.IsDraft);

            var inboxMessages = activeMessages
                .Where(x => x.Message.ReceiverId == userId);

            var model = new MailboxSidebarViewModel
            {
                FullName = $"{user.Name} {user.Surname}",

                Email = user.Email ?? string.Empty,

                ImageUrl = user.ImageUrl,

                InboxCount = await inboxMessages.CountAsync(),

                UnreadCount = await inboxMessages
                    .CountAsync(x => !x.IsRead),

                SentCount = await activeMessages
                    .CountAsync(x =>
                        x.Message.SenderId == userId),

                StarredCount = await activeMessages
                    .CountAsync(x => x.IsStarred),

                DraftCount = await _context.Messages
                    .CountAsync(x =>
                        x.SenderId == userId &&
                        x.IsDraft),

                TrashCount = await _context.MessageUserStates
                    .CountAsync(x =>
                        x.UserId == userId &&
                        x.IsDeleted &&
                        !x.IsPermanentlyDeleted),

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
                                !mc.MessageUserState.Message.IsDraft)
                    })
                    .ToListAsync()
            };

            return View(model);
        }
    }
}
