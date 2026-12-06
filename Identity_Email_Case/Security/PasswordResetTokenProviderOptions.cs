using Microsoft.AspNetCore.Identity;

namespace Identity_Email_Case.Security
{
    public class PasswordResetTokenProviderOptions
        : DataProtectionTokenProviderOptions
    {
        public PasswordResetTokenProviderOptions()
        {
            Name = "PostivaPasswordReset";

            TokenLifespan =
                TimeSpan.FromMinutes(30);
        }
    }
}