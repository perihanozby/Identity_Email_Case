namespace Identity_Email_Case.ViewModels
{
    public class MailboxSidebarViewModel
    {
        // User Information

        public string FullName { get; set; }
            = string.Empty;

        public string Email { get; set; }
            = string.Empty;

        public string? ImageUrl { get; set; }

        // Folder Counts

        public int UnreadCount { get; set; }

        public int InboxCount { get; set; }

        public int SentCount { get; set; }

        public int StarredCount { get; set; }

        public int DraftCount { get; set; }

        public int TrashCount { get; set; }

        // Categories

        public List<CategoryItemViewModel> Categories
        {
            get;
            set;
        } = new();
    }
}