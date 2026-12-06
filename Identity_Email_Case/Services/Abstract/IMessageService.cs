using Identity_Email_Case.Enums;
using Identity_Email_Case.ViewModels;

namespace Identity_Email_Case.Services.Abstract
{
    public interface IMessageService
    {
        // Compose

        Task<MessageSendResult> SendMessageAsync(
            string senderId,
            ComposeMessageViewModel model);

        // Mailbox

        Task<MailboxListViewModel> GetInboxAsync(
            string userId,
            string? searchTerm,
            string? filter);

        Task<MailboxListViewModel> GetSentMessagesAsync(
            string userId,
            string? searchTerm,
            string? filter);

        // Message Detail

        Task<MessageDetailViewModel?> GetMessageDetailAsync(
            string userId,
            int messageId);

        Task<bool> SetReadStatusAsync(
            string userId,
            int messageId,
            bool isRead);

        // Reply & Forward

        Task<ComposeMessageViewModel?> PrepareReplyAsync(
            string userId,
            int messageId);

        Task<ComposeMessageViewModel?> PrepareForwardAsync(
            string userId,
            int messageId);

        // Drafts

        Task<MessageSendResult> SendDraftAsync(
            string userId,
            ComposeMessageViewModel model);

        // Starred

        Task<MailboxListViewModel> GetStarredMessagesAsync(
            string userId,
            string? searchTerm,
            string? filter);

        Task<bool> SetStarredStatusAsync(
            string userId,
            int messageId,
            bool isStarred);

        // Trash

        Task<MailboxListViewModel> GetTrashMessagesAsync(
            string userId,
            string? searchTerm);

        Task<MessageDetailViewModel?> GetTrashMessageDetailAsync(
            string userId,
            int messageId);

        Task<bool> MoveToTrashAsync(
            string userId,
            int messageId);

        Task<bool> RestoreMessageAsync(
            string userId,
            int messageId);

        Task<bool> PermanentlyDeleteMessageAsync(
            string userId,
            int messageId);

        Task<int> EmptyTrashAsync(
            string userId);

        // Categories

        Task<MailboxListViewModel?> GetCategoryMessagesAsync(
            string userId,
            int categoryId,
            string? searchTerm,
            string? filter);


        Task<MailboxListViewModel> SearchMessagesAsync(
    string userId,
    string? searchTerm,
    string? filter);
    }
}