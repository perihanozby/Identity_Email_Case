
using Identity_Email_Case.Context;
using Identity_Email_Case.Entities;
using Identity_Email_Case.Services.Abstract;
using Identity_Email_Case.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Identity_Email_Case.Services.Concrete
{
    public class DraftService : IDraftService
    {
        private readonly EmailContext _context;

        public DraftService(EmailContext context)
        {
            _context = context;
        }

        // Common ownership query

        private IQueryable<Message> GetOwnedDrafts(
            string userId)
        {
            return _context.Messages.Where(x =>
                x.SenderId == userId &&
                x.IsDraft &&
                _context.MessageUserStates.Any(s =>
                    s.MessageId == x.MessageId &&
                    s.UserId == userId &&
                    !s.IsDeleted &&
                    !s.IsPermanentlyDeleted));
        }

        // Create or update draft

        public async Task<int?> SaveDraftAsync(
            string userId,
            SaveDraftViewModel model)
        {
            var receiverEmail =
                model.ReceiverEmail?.Trim() ?? string.Empty;

            var subject =
                model.Subject?.Trim() ?? string.Empty;

            var body =
                model.Body ?? string.Empty;

            if (receiverEmail.Length > 256 ||
                subject.Length > 200 ||
                body.Length > 20000)
            {
                return null;
            }

            if (model.DraftId.HasValue)
            {
                var affectedRows = await GetOwnedDrafts(userId)
                    .Where(x =>
                        x.MessageId == model.DraftId.Value)
                    .ExecuteUpdateAsync(setters => setters

                        .SetProperty(
                            x => x.DraftReceiverEmail,
                            receiverEmail)

                        .SetProperty(
                            x => x.Subject,
                            subject)

                        .SetProperty(
                            x => x.Body,
                            body)

                        .SetProperty(
                            x => x.DraftUpdatedDate,
                            DateTime.UtcNow));

                return affectedRows > 0
                    ? model.DraftId
                    : null;
            }

            var message = new Message
            {
                SenderId = userId,
                ReceiverId = null,

                DraftReceiverEmail = receiverEmail,

                Subject = subject,
                Body = body,

                IsDraft = true,
                SendDate = null,

                DraftUpdatedDate = DateTime.UtcNow
            };

            var userState = new MessageUserState
            {
                Message = message,
                UserId = userId,

                IsRead = true,
                IsStarred = false,
                IsDeleted = false,
                IsPermanentlyDeleted = false,
                DeletedDate = null
            };

            _context.Messages.Add(message);

            _context.MessageUserStates.Add(userState);

            await _context.SaveChangesAsync();

            return message.MessageId;
        }

        // List drafts

        public async Task<DraftListViewModel> GetDraftsAsync(
            string userId,
            string? searchTerm)
        {
            searchTerm =
                searchTerm?.Trim() ?? string.Empty;

            if (searchTerm.Length > 200)
            {
                searchTerm = searchTerm.Substring(0, 200);
            }

            var query = GetOwnedDrafts(userId)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(x =>

                    x.Subject.Contains(searchTerm) ||

                    x.Body.Contains(searchTerm) ||

                    (x.DraftReceiverEmail ?? "")
                        .Contains(searchTerm));
            }

            var drafts = await query

                .OrderByDescending(x =>
                    x.DraftUpdatedDate)

                .ThenByDescending(x =>
                    x.MessageId)

                .Select(x => new DraftListItemViewModel
                {
                    MessageId = x.MessageId,

                    ReceiverEmail =
                        x.DraftReceiverEmail ?? string.Empty,

                    Subject = x.Subject,

                    Preview = x.Body.Length > 100
                        ? x.Body.Substring(0, 100) + "..."
                        : x.Body,

                    UpdatedDate = x.DraftUpdatedDate
                })

                .ToListAsync();

            return new DraftListViewModel
            {
                SearchTerm = searchTerm,
                TotalCount = drafts.Count,
                Drafts = drafts
            };
        }

        // Get draft for editing

        public async Task<SaveDraftViewModel?> GetDraftAsync(
            string userId,
            int draftId)
        {
            return await GetOwnedDrafts(userId)

                .AsNoTracking()

                .Where(x => x.MessageId == draftId)

                .Select(x => new SaveDraftViewModel
                {
                    DraftId = x.MessageId,

                    ReceiverEmail =
                        x.DraftReceiverEmail,

                    Subject = x.Subject,

                    Body = x.Body
                })

                .FirstOrDefaultAsync();
        }

        // Delete draft

        public async Task<bool> DeleteDraftAsync(
            string userId,
            int draftId)
        {
            var affectedRows = await GetOwnedDrafts(userId)

                .Where(x => x.MessageId == draftId)

                .ExecuteDeleteAsync();

            return affectedRows > 0;
        }
    }
}
