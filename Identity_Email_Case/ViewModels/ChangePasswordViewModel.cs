using System.ComponentModel.DataAnnotations;

namespace Identity_Email_Case.ViewModels
{
    public class ChangePasswordViewModel
    {
        [Required(ErrorMessage = "Current password is required.")]
        [DataType(DataType.Password)]
        [StringLength(100)]
        [Display(Name = "Current password")]
        public string CurrentPassword { get; set; }
            = string.Empty;


        [Required(ErrorMessage = "New password is required.")]
        [StringLength(
            100,
            MinimumLength = 8,
            ErrorMessage = "Password must be between 8 and 100 characters.")]
        [DataType(DataType.Password)]
        [Display(Name = "New password")]
        public string NewPassword { get; set; }
            = string.Empty;


        [Required(ErrorMessage = "Confirm your new password.")]
        [DataType(DataType.Password)]
        [StringLength(100)]
        [Compare(
            nameof(NewPassword),
            ErrorMessage = "Passwords do not match.")]
        [Display(Name = "Confirm new password")]
        public string ConfirmPassword { get; set; }
            = string.Empty;
    }
}