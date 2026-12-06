
namespace Identity_Email_Case.ViewModels
{
    public class DraftListItemViewModel
    {
        public int MessageId { get; set; }

        public string ReceiverEmail { get; set; }
            = string.Empty;

        public string Subject { get; set; }
            = string.Empty;

        public string Preview { get; set; }
            = string.Empty;

        public DateTime? UpdatedDate { get; set; }
    }
}
