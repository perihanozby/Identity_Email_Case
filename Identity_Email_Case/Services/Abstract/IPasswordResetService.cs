using Identity_Email_Case.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace Identity_Email_Case.Services.Abstract
{
    public interface IPasswordResetService
    {
        Task SendPasswordResetLinkAsync(
            string email);

        Task<bool> ValidateResetTokenAsync(
            string userId,
            string encodedToken);

        Task<IdentityResult> ResetPasswordAsync(
            ResetPasswordViewModel model);
    }
}