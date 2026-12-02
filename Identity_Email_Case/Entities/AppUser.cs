using Microsoft.AspNetCore.Identity;

namespace Identity_Email_Case.Entities
{
    public class AppUser:IdentityUser
    {
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }

    }
}
