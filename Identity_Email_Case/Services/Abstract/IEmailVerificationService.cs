
using Identity_Email_Case.Entities;
using Identity_Email_Case.Enums;

namespace Identity_Email_Case.Services.Abstract
{
    public interface IEmailVerificationService
    {
        Task<bool> SendVerificationCodeAsync(AppUser user);

        Task<EmailVerificationResult> VerifyCodeAsync(
            string userId,
            string code);
    }
}
