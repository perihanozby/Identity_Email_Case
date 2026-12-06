using System.ComponentModel.DataAnnotations;

namespace Identity_Email_Case.ViewModels
{
    public class UpdateProfileViewModel
    {
        [Required(ErrorMessage = "First name is required.")]
        [StringLength(
            50,
            MinimumLength = 2,
            ErrorMessage = "First name must be between 2 and 50 characters.")]
        [Display(Name = "First name")]
        public string Name { get; set; }
            = string.Empty;


        [Required(ErrorMessage = "Last name is required.")]
        [StringLength(
            50,
            MinimumLength = 2,
            ErrorMessage = "Last name must be between 2 and 50 characters.")]
        [Display(Name = "Last name")]
        public string Surname { get; set; }
            = string.Empty;
    }
}