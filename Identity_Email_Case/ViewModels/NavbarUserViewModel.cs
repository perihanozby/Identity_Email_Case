namespace Identity_Email_Case.ViewModels
{
    public class NavbarUserViewModel
    {
        public string Name { get; set; }
            = string.Empty;

        public string Surname { get; set; }
            = string.Empty;

        public string UserName { get; set; }
            = string.Empty;

        public string Email { get; set; }
            = string.Empty;

        public string? ImageUrl { get; set; }

        public string FullName =>
            $"{Name} {Surname}".Trim();

        public string Initials
        {
            get
            {
                var first =
                    string.IsNullOrWhiteSpace(Name)

                        ? string.Empty

                        : Name.Trim()
                            .Substring(0, 1)
                            .ToUpperInvariant();

                var last =
                    string.IsNullOrWhiteSpace(Surname)

                        ? string.Empty

                        : Surname.Trim()
                            .Substring(0, 1)
                            .ToUpperInvariant();

                var initials = first + last;

                return string.IsNullOrEmpty(initials)

                    ? "?"

                    : initials;
            }
        }
    }
}