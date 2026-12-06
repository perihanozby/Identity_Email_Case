using System.ComponentModel.DataAnnotations;

namespace Identity_Email_Case.ViewModels
{
    public class ResetPasswordViewModel
    {
        [Required]

        [StringLength(450)]

        public string UserId { get; set; }
            = string.Empty;


        [Required]

        [StringLength(4096)]

        public string Token { get; set; }
            = string.Empty;


        [Required(
            ErrorMessage = "New password is required.")]

        [StringLength(
            100,
            MinimumLength = 8,
            ErrorMessage =
                "Password must be between 8 and 100 characters.")]

        [DataType(DataType.Password)]

        [Display(Name = "New password")]

        public string Password { get; set; }
            = string.Empty;


        [Required(
            ErrorMessage = "Confirm your new password.")]

        [StringLength(100)]

        [DataType(DataType.Password)]

        [Compare(
            nameof(Password),
            ErrorMessage = "Passwords do not match.")]

        [Display(Name = "Confirm password")]

        public string ConfirmPassword { get; set; }
            = string.Empty;
    }
}