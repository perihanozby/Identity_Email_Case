
using System.ComponentModel.DataAnnotations;

namespace Identity_Email_Case.ViewModels
{
    public class SaveDraftViewModel
    {
        public int? DraftId { get; set; }

        [StringLength(256)]
        public string? ReceiverEmail { get; set; }

        [StringLength(200,
            ErrorMessage = "Subject cannot exceed 200 characters.")]
        public string? Subject { get; set; }

        [StringLength(20000,
            ErrorMessage = "Message cannot exceed 20000 characters.")]
        public string? Body { get; set; }
    }
}
