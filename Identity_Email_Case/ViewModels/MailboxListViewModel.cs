namespace Identity_Email_Case.ViewModels
{
    public class MailboxListViewModel
    {
        public string FolderName { get; set; } = string.Empty;

        public string SearchTerm { get; set; } = string.Empty;

        public string Filter { get; set; } = "all";

        public int TotalCount { get; set; }

        public List<MessageListItemViewModel> Messages
        {
            get;
            set;
        } = new();

        public int? SelectedMessageId { get; set; }

        public MessageDetailViewModel? SelectedMessage { get; set; }

        // Category Folder

        public int? CategoryId { get; set; }

        public string? CategoryName { get; set; }

        public string? CategoryColor { get; set; }
    }
}