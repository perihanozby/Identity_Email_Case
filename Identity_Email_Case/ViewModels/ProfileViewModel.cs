namespace Identity_Email_Case.ViewModels
{
    public class ProfileViewModel
    {
        public string UserName { get; set; }
            = string.Empty;

        public string Email { get; set; }
            = string.Empty;

        public bool EmailConfirmed { get; set; }

        public string? ImageUrl { get; set; }

        public UpdateProfileViewModel Profile { get; set; }
            = new();

        public ChangePasswordViewModel Password { get; set; }
            = new();

        public string FullName =>
            $"{Profile.Name} {Profile.Surname}".Trim();

        public string Initials
        {
            get
            {
                var firstInitial =
                    string.IsNullOrWhiteSpace(Profile.Name)

                        ? string.Empty

                        : Profile.Name.Trim()
                            .Substring(0, 1)
                            .ToUpperInvariant();

                var lastInitial =
                    string.IsNullOrWhiteSpace(Profile.Surname)

                        ? string.Empty

                        : Profile.Surname.Trim()
                            .Substring(0, 1)
                            .ToUpperInvariant();

                var initials = firstInitial + lastInitial;

                return string.IsNullOrEmpty(initials)

                    ? "?"

                    : initials;
            }
        }
    }
}