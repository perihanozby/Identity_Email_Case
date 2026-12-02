
using System.ComponentModel.DataAnnotations;

namespace Identity_Email_Case.ViewModels
{
    public class VerificationViewModel
    {
        [Required(ErrorMessage = "Verification code is required.")]
        [RegularExpression(
            @"^[0-9]{6}$",
            ErrorMessage = "Enter a valid 6-digit verification code.")]
        [Display(Name = "Verification Code")]
        public string Code { get; set; } = string.Empty;
    }
}
