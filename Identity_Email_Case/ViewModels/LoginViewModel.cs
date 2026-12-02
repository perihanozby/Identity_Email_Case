
using System.ComponentModel.DataAnnotations;

namespace Identity_Email_Case.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Email or username is required.")]
        [StringLength(256)]
        [Display(Name = "Email or Username")]
        public string EmailOrUserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        [StringLength(100)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Remember me")]
        public bool RememberMe { get; set; }
    }
}
