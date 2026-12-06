
using Identity_Email_Case.Context;
using Identity_Email_Case.Entities;
using Identity_Email_Case.Enums;
using Identity_Email_Case.Services.Abstract;
using Identity_Email_Case.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Identity_Email_Case.Services.Concrete
{
    public class MessageService : IMessageService
    {
        private readonly EmailContext _context;

        private readonly UserManager<AppUser> _userManager;

        private readonly ILogger<MessageService> _logger;

        public MessageService(
            EmailContext context,
            UserManager<AppUser> userManager,
            ILogger<MessageService> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        public async Task<MessageSendResult> SendMessageAsync(string senderId,ComposeMessageViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.ReceiverEmail) ||
                string.IsNullOrWhiteSpace(model.Subject) ||
                string.IsNullOrWhiteSpace(model.Body) ||
                model.ReceiverEmail.Length > 256 ||
                model.Subject.Length > 200 ||
                model.Body.Length > 20000)
            {
                return MessageSendResult.InvalidMessage;
            }

            try
            {
                var sender = await _userManager
                    .FindByIdAsync(senderId);

                if (sender == null || !sender.EmailConfirmed)
                {
                    return MessageSendResult.SenderNotFound;
                }

                var receiver = await _userManager
                    .FindByEmailAsync(model.ReceiverEmail.Trim());

                if (receiver == null)
                {
                    return MessageSendResult.ReceiverNotFound;
                }

                if (receiver.Id == senderId)
                {
                    return MessageSendResult.CannotSendToSelf;
                }

                if (!receiver.EmailConfirmed)
                {
                    return MessageSendResult.ReceiverNotVerified;
                }

                var message = new Message
                {
                    SenderId = senderId,

                    ReceiverId = receiver.Id,

                    Subject = model.Subject.Trim(),

                    Body = model.Body.Trim(),

                    SendDate = DateTime.UtcNow,

                    IsDraft = false
                };

                var senderState = new MessageUserState
                {
                    Message = message,

                    UserId = senderId,

                    IsRead = true,

                    IsStarred = false,

                    IsDeleted = false,

                    IsPermanentlyDeleted = false
                };

                var receiverState = new MessageUserState
                {
                    Message = message,

                    UserId = receiver.Id,

                    IsRead = false,

                    IsStarred = false,

                    IsDeleted = false,

                    IsPermanentlyDeleted = false
                };

                _context.Messages.Add(message);

                _context.MessageUserStates.AddRange(
                    senderState,
                    receiverState);

                await _context.SaveChangesAsync();

                return MessageSendResult.Success;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Message could not be sent.");

                return MessageSendResult.Failed;
            }
        }


        public async Task<MailboxListViewModel> GetInboxAsync( string userId, string? searchTerm, string? filter)
        {
            var query = _context.MessageUserStates
                .AsNoTracking()
                .Where(x =>
                    x.UserId == userId &&
                    x.Message.ReceiverId == userId &&
                    !x.Message.IsDraft &&
                    !x.IsDeleted &&
                    !x.IsPermanentlyDeleted);

            return await BuildMailboxListAsync(
                query,
                "Inbox",
                searchTerm,
                filter);
        }


        public async Task<MailboxListViewModel> GetSentMessagesAsync(string userId,string? searchTerm,string? filter)
        {
            var query = _context.MessageUserStates
                .AsNoTracking()
                .Where(x =>
                    x.UserId == userId &&
                    x.Message.SenderId == userId &&
                    !x.Message.IsDraft &&
                    !x.IsDeleted &&
                    !x.IsPermanentlyDeleted);

            return await BuildMailboxListAsync(
                query,
                "Sent",
                searchTerm,
                filter);
        }




        private async Task<MailboxListViewModel>BuildMailboxListAsync(

                IQueryable<MessageUserState> query,

                string folderName,

                string? searchTerm,

                string? filter)
        {
            // ==========================================
            // NORMALIZE SEARCH TERM
            // ==========================================

            searchTerm = searchTerm?.Trim()
                ?? string.Empty;

            if (searchTerm.Length > 200)
            {
                searchTerm = searchTerm.Substring(0, 200);
            }


            // ==========================================
            // NORMALIZE FILTER
            // ==========================================

            filter = filter?.Trim().ToLowerInvariant()
                ?? "all";

            var supportsUnread =

                folderName == "Inbox" ||

                folderName == "Starred" ||

                folderName == "Category" ||

                folderName == "Search";


            var supportsStarred =

                folderName == "Inbox" ||

                folderName == "Sent" ||

                folderName == "Category" ||

                folderName == "Search";


            filter = filter switch
            {
                "unread" when supportsUnread => "unread",

                "starred" when supportsStarred => "starred",

                _ => "all"
            };


            // ==========================================
            // SEARCH
            // ==========================================

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(x =>

                    x.Message.Subject.Contains(searchTerm) ||

                    x.Message.Body.Contains(searchTerm) ||

                    (
                        x.Message.Sender.Name + " " +
                        x.Message.Sender.Surname
                    ).Contains(searchTerm) ||

                    (
                        x.Message.Sender.Email != null &&

                        x.Message.Sender.Email.Contains(
                            searchTerm)
                    ) ||

                    (
                        x.Message.Receiver != null &&

                        (
                            (
                                x.Message.Receiver.Name + " " +
                                x.Message.Receiver.Surname
                            ).Contains(searchTerm) ||

                            (
                                x.Message.Receiver.Email != null &&

                                x.Message.Receiver.Email.Contains(
                                    searchTerm)
                            )
                        )
                    ));
            }


            // ==========================================
            // FILTER
            // ==========================================

            if (filter == "unread")
            {
                query = query.Where(x => !x.IsRead);
            }

            if (filter == "starred")
            {
                query = query.Where(x => x.IsStarred);
            }


            // ==========================================
            // SORTING
            // ==========================================

            var orderedQuery = folderName == "Trash"

                ? query
                    .OrderByDescending(x => x.DeletedDate)
                    .ThenByDescending(x => x.MessageId)

                : query
                    .OrderByDescending(x => x.Message.SendDate)
                    .ThenByDescending(x => x.MessageId);


            // ==========================================
            // VIEW MODEL PROJECTION
            // ==========================================

            var messages = await orderedQuery

                .Select(x => new MessageListItemViewModel
                {
                    MessageId = x.MessageId,

                    SenderName =

                        x.Message.Sender.Name + " " +

                        x.Message.Sender.Surname,

                    SenderEmail =
                        x.Message.Sender.Email ?? string.Empty,

                    SenderImageUrl =
                        x.Message.Sender.ImageUrl,


                    ReceiverName =

                        x.Message.Receiver != null

                            ? x.Message.Receiver.Name + " " +
                              x.Message.Receiver.Surname

                            : string.Empty,

                    ReceiverEmail =

                        x.Message.Receiver != null

                            ? x.Message.Receiver.Email
                                ?? string.Empty

                            : string.Empty,

                    ReceiverImageUrl =

                        x.Message.Receiver != null

                            ? x.Message.Receiver.ImageUrl

                            : null,


                    Subject = x.Message.Subject,

                    Preview = x.Message.Body.Length > 100

                        ? x.Message.Body.Substring(0, 100) + "..."

                        : x.Message.Body,

                    SendDate = x.Message.SendDate,

                    IsRead = x.IsRead,

                    IsStarred = x.IsStarred,

                    IsSender = x.Message.SenderId == x.UserId,

                    IsDeleted = x.IsDeleted,

                    DeletedDate = x.DeletedDate,


                    Categories = _context.MessageCategories

                        .Where(mc =>

                            mc.MessageUserStateId ==
                                x.MessageUserStateId)

                        .OrderBy(mc => mc.CategoryId)

                        .Select(mc =>
                            new MessageCategoryViewModel
                            {
                                CategoryId =
                                    mc.CategoryId,

                                CategoryName =
                                    mc.Category.CategoryName,

                                Color =
                                    mc.Category.Color,

                                IsAssigned = true
                            })

                        .ToList()
                })

                .ToListAsync();


            return new MailboxListViewModel
            {
                FolderName = folderName,

                SearchTerm = searchTerm,

                Filter = filter,

                TotalCount = messages.Count,

                Messages = messages
            };
        }

        public async Task<MessageDetailViewModel?> GetMessageDetailAsync(
            string userId,
            int messageId)
        {
            var message = await GetOwnedMessageStates(userId)

                .AsNoTracking()

                .Where(x =>
                    x.MessageId == messageId &&
                    !x.IsDeleted)

                .Select(x => new MessageDetailViewModel
                {
                    MessageId = x.MessageId,

                    SenderName =
                        x.Message.Sender.Name + " " +
                        x.Message.Sender.Surname,

                    SenderEmail =
                        x.Message.Sender.Email ?? string.Empty,

                    SenderImageUrl =
                        x.Message.Sender.ImageUrl,

                    ReceiverName =
                        x.Message.Receiver != null

                            ? x.Message.Receiver.Name + " " +
                              x.Message.Receiver.Surname

                            : string.Empty,

                    ReceiverEmail =
                        x.Message.Receiver != null

                            ? x.Message.Receiver.Email ?? string.Empty

                            : string.Empty,

                    ReceiverImageUrl =
                        x.Message.Receiver != null

                            ? x.Message.Receiver.ImageUrl

                            : null,

                    Subject = x.Message.Subject,

                    Body = x.Message.Body,

                    SendDate = x.Message.SendDate,

                    IsRead = x.IsRead,

                    IsStarred = x.IsStarred,

                    IsSender = x.Message.SenderId == userId,

                    IsDeleted = x.IsDeleted,

                    DeletedDate = x.DeletedDate,

                    Categories = _context.MessageCategories

                        .Where(mc =>
                            mc.MessageUserStateId ==
                                x.MessageUserStateId)

                        .OrderBy(mc => mc.CategoryId)

                        .Select(mc => new MessageCategoryViewModel
                        {
                            CategoryId = mc.CategoryId,

                            CategoryName =
                                mc.Category.CategoryName,

                            Color = mc.Category.Color,

                            IsAssigned = true
                        })

                        .ToList()
                })

                .FirstOrDefaultAsync();

            if (message == null)
            {
                return null;
            }

            var assignedCategoryIds = message.Categories

                .Select(x => x.CategoryId)

                .ToHashSet();

            message.AvailableCategories =
                await _context.Categories

                    .AsNoTracking()

                    .OrderBy(x => x.CategoryId)

                    .Select(x => new MessageCategoryViewModel
                    {
                        CategoryId = x.CategoryId,

                        CategoryName = x.CategoryName,

                        Color = x.Color
                    })

                    .ToListAsync();

            foreach (var category in message.AvailableCategories)
            {
                category.IsAssigned =
                    assignedCategoryIds.Contains(
                        category.CategoryId);
            }

            return message;
        }
      

        public async Task<bool> SetReadStatusAsync(
            string userId,
            int messageId,
            bool isRead)
        {
            var affectedRows = await _context.MessageUserStates
                .Where(x =>
                    x.UserId == userId &&
                    x.MessageId == messageId &&
                    !x.IsDeleted &&
                    !x.IsPermanentlyDeleted &&
                    !x.Message.IsDraft &&
                    (
                        x.Message.SenderId == userId ||
                        x.Message.ReceiverId == userId
                    ))
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.IsRead, isRead));

            return affectedRows > 0;
        }


        private static string PrepareSubject(
            string subject,
            string prefix)
        {
            subject = subject.Trim();

            var result = subject.StartsWith(
                prefix,
                StringComparison.OrdinalIgnoreCase)
                    ? subject
                    : $"{prefix} {subject}";

            return result.Length > 200
                ? result.Substring(0, 200)
                : result;
        }


        private static string PrepareQuotedBody(
            MessageDetailViewModel message,
            bool isForward)
        {
            var separator = isForward
                ? "----- Forwarded Message -----"
                : "----- Original Message -----";

            var sendDate = message.SendDate.HasValue
                ? message.SendDate.Value
                    .ToString("dd MMM yyyy HH:mm") + " UTC"
                : "Unknown date";

            var quotedBody =
                $"\n\n{separator}\n" +
                $"From: {message.SenderName} <{message.SenderEmail}>\n" +
                $"To: {message.ReceiverName} <{message.ReceiverEmail}>\n" +
                $"Date: {sendDate}\n" +
                $"Subject: {message.Subject}\n\n" +
                message.Body;

            const int maxQuotedLength = 15000;

            if (quotedBody.Length > maxQuotedLength)
            {
                const string notice = "\n\n[Original message truncated]";

                quotedBody = quotedBody.Substring(
                    0,
                    maxQuotedLength - notice.Length) + notice;
            }

            return quotedBody;
        }


        public async Task<ComposeMessageViewModel?> PrepareReplyAsync(
            string userId,
            int messageId)
        {
            var message = await GetMessageDetailAsync(
                userId,
                messageId);

            if (message == null)
            {
                return null;
            }

            var receiverEmail = message.IsSender
                ? message.ReceiverEmail
                : message.SenderEmail;

            if (string.IsNullOrWhiteSpace(receiverEmail))
            {
                return null;
            }

            return new ComposeMessageViewModel
            {
                ReceiverEmail = receiverEmail,

                Subject = PrepareSubject(
                    message.Subject,
                    "Re:"),

                Body = PrepareQuotedBody(
                    message,
                    false),

                Mode = ComposeMode.Reply,

                OriginalMessageId = message.MessageId
            };
        }


        public async Task<ComposeMessageViewModel?> PrepareForwardAsync(
            string userId,
            int messageId)
        {
            var message = await GetMessageDetailAsync(
                userId,
                messageId);

            if (message == null)
            {
                return null;
            }

            return new ComposeMessageViewModel
            {
                ReceiverEmail = string.Empty,

                Subject = PrepareSubject(
                    message.Subject,
                    "Fwd:"),

                Body = PrepareQuotedBody(
                    message,
                    true),

                Mode = ComposeMode.Forward,

                OriginalMessageId = message.MessageId
            };
        }


        public async Task<MessageSendResult> SendDraftAsync(
            string userId,
            ComposeMessageViewModel model)
        {
            if (!model.DraftId.HasValue)
            {
                return MessageSendResult.DraftNotFound;
            }

            if (string.IsNullOrWhiteSpace(model.ReceiverEmail) ||
                string.IsNullOrWhiteSpace(model.Subject) ||
                string.IsNullOrWhiteSpace(model.Body) ||
                model.ReceiverEmail.Length > 256 ||
                model.Subject.Length > 200 ||
                model.Body.Length > 20000)
            {
                return MessageSendResult.InvalidMessage;
            }

            var sender = await _userManager.FindByIdAsync(userId);

            if (sender == null || !sender.EmailConfirmed)
            {
                return MessageSendResult.SenderNotFound;
            }

            var receiver = await _userManager.FindByEmailAsync(
                model.ReceiverEmail.Trim());

            if (receiver == null)
            {
                return MessageSendResult.ReceiverNotFound;
            }

            if (!receiver.EmailConfirmed)
            {
                return MessageSendResult.ReceiverNotVerified;
            }

            if (receiver.Id == userId)
            {
                return MessageSendResult.CannotSendToSelf;
            }

            try
            {
                await using var transaction =
                    await _context.Database.BeginTransactionAsync();

                var affectedRows = await _context.Messages

                    .Where(x =>
                        x.MessageId == model.DraftId.Value &&
                        x.SenderId == userId &&
                        x.IsDraft &&
                        _context.MessageUserStates.Any(s =>
                            s.MessageId == x.MessageId &&
                            s.UserId == userId &&
                            !s.IsDeleted &&
                            !s.IsPermanentlyDeleted))

                    .ExecuteUpdateAsync(setters => setters

                        .SetProperty(
                            x => x.ReceiverId,
                            receiver.Id)

                        .SetProperty(
                            x => x.Subject,
                            model.Subject.Trim())

                        .SetProperty(
                            x => x.Body,
                            model.Body.Trim())

                        .SetProperty(
                            x => x.SendDate,
                            DateTime.UtcNow)

                        .SetProperty(
                            x => x.IsDraft,
                            false)

                        .SetProperty(
                            x => x.DraftReceiverEmail,
                            (string?)null)

                        .SetProperty(
                            x => x.DraftUpdatedDate,
                            (DateTime?)null));

                if (affectedRows == 0)
                {
                    await transaction.RollbackAsync();

                    return MessageSendResult.DraftNotFound;
                }

                var receiverState = new MessageUserState
                {
                    MessageId = model.DraftId.Value,
                    UserId = receiver.Id,

                    IsRead = false,
                    IsStarred = false,
                    IsDeleted = false,
                    IsPermanentlyDeleted = false,
                    DeletedDate = null
                };

                _context.MessageUserStates.Add(receiverState);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return MessageSendResult.Success;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to send draft {DraftId} for user {UserId}",
                    model.DraftId,
                    userId);

                return MessageSendResult.Failed;
            }
        }




        public async Task<MailboxListViewModel> GetStarredMessagesAsync(
            string userId,
            string? searchTerm,
            string? filter)
        {
            var query = _context.MessageUserStates

                .AsNoTracking()

                .Where(x =>
                    x.UserId == userId &&
                    x.IsStarred &&
                    !x.IsDeleted &&
                    !x.IsPermanentlyDeleted &&
                    !x.Message.IsDraft &&
                    (
                        x.Message.SenderId == userId ||
                        x.Message.ReceiverId == userId
                    ));

            return await BuildMailboxListAsync(
                query,
                "Starred",
                searchTerm,
                filter);
        }


        public async Task<bool> SetStarredStatusAsync(
            string userId,
            int messageId,
            bool isStarred)
        {
            var affectedRows = await _context.MessageUserStates

                .Where(x =>
                    x.UserId == userId &&
                    x.MessageId == messageId &&
                    !x.IsDeleted &&
                    !x.IsPermanentlyDeleted &&
                    !x.Message.IsDraft &&
                    (
                        x.Message.SenderId == userId ||
                        x.Message.ReceiverId == userId
                    ))

                .ExecuteUpdateAsync(setters => setters

                    .SetProperty(
                        x => x.IsStarred,
                        isStarred));

            return affectedRows > 0;
        }


        private IQueryable<MessageUserState> GetOwnedMessageStates(
            string userId)
        {
            return _context.MessageUserStates

                .Where(x =>
                    x.UserId == userId &&

                    !x.Message.IsDraft &&

                    !x.IsPermanentlyDeleted &&

                    (
                        x.Message.SenderId == userId ||
                        x.Message.ReceiverId == userId
                    ));
        }


        public async Task<MailboxListViewModel> GetTrashMessagesAsync(
            string userId,
            string? searchTerm)
        {
            var query = GetOwnedMessageStates(userId)

                .AsNoTracking()

                .Where(x => x.IsDeleted);

            return await BuildMailboxListAsync(
                query,
                "Trash",
                searchTerm,
                "all");
        }


        public async Task<bool> MoveToTrashAsync(
            string userId,
            int messageId)
        {
            var deletedDate = DateTime.UtcNow;

            var affectedRows = await GetOwnedMessageStates(userId)

                .Where(x =>
                    x.MessageId == messageId &&
                    !x.IsDeleted)

                .ExecuteUpdateAsync(setters => setters

                    .SetProperty(
                        x => x.IsDeleted,
                        true)

                    .SetProperty(
                        x => x.DeletedDate,
                        deletedDate));

            return affectedRows > 0;
        }


        public async Task<bool> RestoreMessageAsync(
            string userId,
            int messageId)
        {
            var affectedRows = await GetOwnedMessageStates(userId)

                .Where(x =>
                    x.MessageId == messageId &&
                    x.IsDeleted)

                .ExecuteUpdateAsync(setters => setters

                    .SetProperty(
                        x => x.IsDeleted,
                        false)

                    .SetProperty(
                        x => x.DeletedDate,
                        (DateTime?)null));

            return affectedRows > 0;
        }


        public async Task<bool> PermanentlyDeleteMessageAsync(
            string userId,
            int messageId)
        {
            var affectedRows = await GetOwnedMessageStates(userId)

                .Where(x =>
                    x.MessageId == messageId &&
                    x.IsDeleted)

                .ExecuteUpdateAsync(setters => setters

                    .SetProperty(
                        x => x.IsPermanentlyDeleted,
                        true));

            return affectedRows > 0;
        }


        public async Task<int> EmptyTrashAsync(
            string userId)
        {
            var affectedRows = await GetOwnedMessageStates(userId)

                .Where(x => x.IsDeleted)

                .ExecuteUpdateAsync(setters => setters

                    .SetProperty(
                        x => x.IsPermanentlyDeleted,
                        true));

            return affectedRows;
        }


        public async Task<MessageDetailViewModel?> GetTrashMessageDetailAsync(
            string userId,
            int messageId)
        {
            return await GetOwnedMessageStates(userId)

                .AsNoTracking()

                .Where(x =>
                    x.MessageId == messageId &&
                    x.IsDeleted)

                .Select(x => new MessageDetailViewModel
                {
                    MessageId = x.MessageId,

                    SenderName =
                        x.Message.Sender.Name + " " +
                        x.Message.Sender.Surname,

                    SenderEmail =
                        x.Message.Sender.Email ?? string.Empty,

                    SenderImageUrl =
                        x.Message.Sender.ImageUrl,

                    ReceiverName =
                        x.Message.Receiver != null

                            ? x.Message.Receiver.Name + " " +
                              x.Message.Receiver.Surname

                            : string.Empty,

                    ReceiverEmail =
                        x.Message.Receiver != null

                            ? x.Message.Receiver.Email ?? string.Empty

                            : string.Empty,

                    ReceiverImageUrl =
                        x.Message.Receiver != null

                            ? x.Message.Receiver.ImageUrl

                            : null,

                    Subject = x.Message.Subject,

                    Body = x.Message.Body,

                    SendDate = x.Message.SendDate,

                    IsRead = x.IsRead,

                    IsStarred = x.IsStarred,

                    IsSender = x.Message.SenderId == userId,

                    IsDeleted = x.IsDeleted,

                    DeletedDate = x.DeletedDate,

                    Categories = _context.MessageCategories

                        .Where(mc =>
                            mc.MessageUserStateId ==
                                x.MessageUserStateId)

                        .OrderBy(mc => mc.CategoryId)

                        .Select(mc => new MessageCategoryViewModel
                        {
                            CategoryId = mc.CategoryId,

                            CategoryName =
                                mc.Category.CategoryName,

                            Color = mc.Category.Color,

                            IsAssigned = true
                        })

                        .ToList()
                })

                .FirstOrDefaultAsync();
        }

        public async Task<MailboxListViewModel?> GetCategoryMessagesAsync(
    string userId,
    int categoryId,
    string? searchTerm,
    string? filter)
        {
            var category = await _context.Categories

                .AsNoTracking()

                .Where(x => x.CategoryId == categoryId)

                .Select(x => new
                {
                    x.CategoryId,

                    x.CategoryName,

                    x.Color
                })

                .FirstOrDefaultAsync();

            if (category == null)
            {
                return null;
            }

            var query = GetOwnedMessageStates(userId)

                .AsNoTracking()

                .Where(x =>
                    !x.IsDeleted &&

                    _context.MessageCategories.Any(mc =>

                        mc.MessageUserStateId ==
                            x.MessageUserStateId &&

                        mc.CategoryId == categoryId));

            var model = await BuildMailboxListAsync(
                query,
                "Category",
                searchTerm,
                filter);

            model.CategoryId = category.CategoryId;

            model.CategoryName = category.CategoryName;

            model.CategoryColor = category.Color;

            return model;
        }


        public async Task<MailboxListViewModel>SearchMessagesAsync(
                string userId,
                string? searchTerm,
                string? filter)
        {
            searchTerm = searchTerm?.Trim();

            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return new MailboxListViewModel
                {
                    FolderName = "Search",

                    SearchTerm = string.Empty,

                    Filter = "all",

                    TotalCount = 0,

                    Messages = new()
                };
            }

            var query = GetOwnedMessageStates(userId)

                .AsNoTracking()

                .Where(x => !x.IsDeleted);


            return await BuildMailboxListAsync(

                query,

                "Search",

                searchTerm,

                filter);
        }


    }
}
