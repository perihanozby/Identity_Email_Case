using System.ComponentModel.DataAnnotations;

namespace Identity_Email_Case.ViewModels
{
    public class ForgotPasswordViewModel
    {
        [Required(
            ErrorMessage = "Email address is required.")]

        [EmailAddress(
            ErrorMessage = "Enter a valid email address.")]

        [StringLength(256)]

        [Display(Name = "Email address")]

        public string Email { get; set; }
            = string.Empty;
    }
}