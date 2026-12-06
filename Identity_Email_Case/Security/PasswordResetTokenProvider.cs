using Identity_Email_Case.Entities;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Identity_Email_Case.Security
{
    public class PasswordResetTokenProvider
        : DataProtectorTokenProvider<AppUser>
    {
        public PasswordResetTokenProvider(
            IDataProtectionProvider dataProtectionProvider,

            IOptions<PasswordResetTokenProviderOptions> options,

            ILogger<DataProtectorTokenProvider<AppUser>> logger)

            : base(
                dataProtectionProvider,
                options,
                logger)
        {
        }
    }
}