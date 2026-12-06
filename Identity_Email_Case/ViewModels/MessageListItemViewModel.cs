namespace Identity_Email_Case.ViewModels
{
    public class MessageListItemViewModel
    {
        public int MessageId { get; set; }

        public string SenderName { get; set; } = string.Empty;

        public string SenderEmail { get; set; } = string.Empty;

        public string? SenderImageUrl { get; set; }

        public string ReceiverName { get; set; } = string.Empty;

        public string ReceiverEmail { get; set; } = string.Empty;

        public string? ReceiverImageUrl { get; set; }

        public string Subject { get; set; } = string.Empty;

        public string Preview { get; set; } = string.Empty;

        public DateTime? SendDate { get; set; }

        public bool IsRead { get; set; }

        public bool IsStarred { get; set; }

        public bool IsSender { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime? DeletedDate { get; set; }

        // Categories

        public List<MessageCategoryViewModel> Categories
        {
            get;
            set;
        } = new();
    }
}