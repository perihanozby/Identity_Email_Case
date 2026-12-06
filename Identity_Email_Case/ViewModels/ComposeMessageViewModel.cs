
using System.ComponentModel.DataAnnotations;
using Identity_Email_Case.Enums;

namespace Identity_Email_Case.ViewModels
{
    public class ComposeMessageViewModel
    {
        [Required(ErrorMessage = "Recipient email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [StringLength(256)]
        [Display(Name = "To")]
        public string ReceiverEmail { get; set; }
            = string.Empty;

        [Required(ErrorMessage = "Subject is required.")]
        [StringLength(200,
            ErrorMessage = "Subject cannot exceed 200 characters.")]
        [Display(Name = "Subject")]
        public string Subject { get; set; }
            = string.Empty;

        [Required(ErrorMessage = "Message body is required.")]
        [StringLength(20000,
            ErrorMessage = "Message cannot exceed 20000 characters.")]
        [Display(Name = "Message")]
        public string Body { get; set; }
            = string.Empty;

        public ComposeMode Mode { get; set; }
            = ComposeMode.New;

        public int? OriginalMessageId { get; set; }
        public int? DraftId { get; set; }
    }
}
