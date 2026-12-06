using Identity_Email_Case.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace Identity_Email_Case.Services.Abstract
{
    public interface IProfileService
    {
        Task<ProfileViewModel?> GetProfileAsync(
            string userId);

        Task<NavbarUserViewModel?> GetNavbarUserAsync(
            string userId);

        Task<IdentityResult> UpdateProfileAsync(
            string userId,
            UpdateProfileViewModel model);

        Task<IdentityResult> ChangePasswordAsync(
            string userId,
            ChangePasswordViewModel model);

        Task<IdentityResult> UpdateProfileImageAsync(
            string userId,
            string? imageUrl);
    }
}