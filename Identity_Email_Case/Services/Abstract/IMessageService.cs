
using Identity_Email_Case.Enums;
using Identity_Email_Case.ViewModels;

namespace Identity_Email_Case.Services.Abstract
{
    public interface IMessageService
    {
        Task<MessageSendResult> SendMessageAsync(
            string senderId,
            ComposeMessageViewModel model);

        Task<MailboxListViewModel> GetInboxAsync(
            string userId,
            string? searchTerm,
            string? filter);

        Task<MailboxListViewModel> GetSentMessagesAsync(
            string userId,
            string? searchTerm,
            string? filter);

        Task<MessageDetailViewModel?> GetMessageDetailAsync(
            string userId,
            int messageId);

        Task<bool> SetReadStatusAsync(
            string userId,
            int messageId,
            bool isRead);

        Task<ComposeMessageViewModel?> PrepareReplyAsync(
            string userId,
            int messageId);

        Task<ComposeMessageViewModel?> PrepareForwardAsync(
            string userId,
            int messageId);

        Task<MessageSendResult> SendDraftAsync(
            string userId,
            ComposeMessageViewModel model);

        // Starred Messages

        Task<MailboxListViewModel> GetStarredMessagesAsync(
            string userId,
            string? searchTerm,
            string? filter);

        Task<bool> SetStarredStatusAsync(
            string userId,
            int messageId,
            bool isStarred);
    }
}
