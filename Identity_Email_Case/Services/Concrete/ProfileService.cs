using Identity_Email_Case.Entities;
using Identity_Email_Case.Services.Abstract;
using Identity_Email_Case.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace Identity_Email_Case.Services.Concrete
{
    public class ProfileService : IProfileService
    {
        private readonly UserManager<AppUser> _userManager;

        public ProfileService(
            UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }


        // ==========================================
        // GET PROFILE
        // ==========================================

        public async Task<ProfileViewModel?> GetProfileAsync(
            string userId)
        {
            var user = await _userManager
                .FindByIdAsync(userId);

            if (user == null)
            {
                return null;
            }

            return new ProfileViewModel
            {
                UserName = user.UserName
                    ?? string.Empty,

                Email = user.Email
                    ?? string.Empty,

                EmailConfirmed = user.EmailConfirmed,

                ImageUrl = user.ImageUrl,

                Profile = new UpdateProfileViewModel
                {
                    Name = user.Name,

                    Surname = user.Surname
                },

                Password = new ChangePasswordViewModel()
            };
        }


        // ==========================================
        // GET NAVBAR USER
        // ==========================================

        public async Task<NavbarUserViewModel?> GetNavbarUserAsync(
            string userId)
        {
            var user = await _userManager
                .FindByIdAsync(userId);

            if (user == null)
            {
                return null;
            }

            return new NavbarUserViewModel
            {
                Name = user.Name,

                Surname = user.Surname,

                UserName = user.UserName
                    ?? string.Empty,

                Email = user.Email
                    ?? string.Empty,

                ImageUrl = user.ImageUrl
            };
        }


        // ==========================================
        // UPDATE PROFILE
        // ==========================================

        public async Task<IdentityResult> UpdateProfileAsync(
            string userId,
            UpdateProfileViewModel model)
        {
            var user = await _userManager
                .FindByIdAsync(userId);

            if (user == null)
            {
                return UserNotFoundResult();
            }

            var name = model.Name?.Trim()
                ?? string.Empty;

            var surname = model.Surname?.Trim()
                ?? string.Empty;

            if (name.Length < 2 || name.Length > 50)
            {
                return IdentityResult.Failed(
                    new IdentityError
                    {
                        Code = "InvalidName",

                        Description =
                            "First name must be between 2 and 50 characters."
                    });
            }

            if (surname.Length < 2 || surname.Length > 50)
            {
                return IdentityResult.Failed(
                    new IdentityError
                    {
                        Code = "InvalidSurname",

                        Description =
                            "Last name must be between 2 and 50 characters."
                    });
            }

            user.Name = name;

            user.Surname = surname;

            return await _userManager.UpdateAsync(user);
        }


        // ==========================================
        // CHANGE PASSWORD
        // ==========================================

        public async Task<IdentityResult> ChangePasswordAsync(
            string userId,
            ChangePasswordViewModel model)
        {
            var user = await _userManager
                .FindByIdAsync(userId);

            if (user == null)
            {
                return UserNotFoundResult();
            }

            if (string.IsNullOrWhiteSpace(
                    model.CurrentPassword) ||

                string.IsNullOrWhiteSpace(
                    model.NewPassword))
            {
                return IdentityResult.Failed(
                    new IdentityError
                    {
                        Code = "PasswordRequired",

                        Description =
                            "Current and new passwords are required."
                    });
            }

            if (model.NewPassword.Length > 100 ||
                model.CurrentPassword.Length > 100)
            {
                return IdentityResult.Failed(
                    new IdentityError
                    {
                        Code = "PasswordTooLong",

                        Description =
                            "Password cannot exceed 100 characters."
                    });
            }

            if (!string.Equals(
                model.NewPassword,
                model.ConfirmPassword,
                StringComparison.Ordinal))
            {
                return IdentityResult.Failed(
                    new IdentityError
                    {
                        Code = "PasswordMismatch",

                        Description =
                            "New passwords do not match."
                    });
            }

            if (string.Equals(
                model.CurrentPassword,
                model.NewPassword,
                StringComparison.Ordinal))
            {
                return IdentityResult.Failed(
                    new IdentityError
                    {
                        Code = "SamePassword",

                        Description =
                            "New password must be different from the current password."
                    });
            }

            return await _userManager.ChangePasswordAsync(
                user,

                model.CurrentPassword,

                model.NewPassword);
        }


        // ==========================================
        // UPDATE PROFILE IMAGE
        // ==========================================

        public async Task<IdentityResult> UpdateProfileImageAsync(
            string userId,
            string? imageUrl)
        {
            var user = await _userManager
                .FindByIdAsync(userId);

            if (user == null)
            {
                return UserNotFoundResult();
            }

            if (imageUrl != null &&
                imageUrl.Length > 500)
            {
                return IdentityResult.Failed(
                    new IdentityError
                    {
                        Code = "InvalidImageUrl",

                        Description =
                            "Profile image path is invalid."
                    });
            }

            user.ImageUrl = imageUrl;

            return await _userManager.UpdateAsync(user);
        }


        // ==========================================
        // HELPER METHOD
        // ==========================================

        private static IdentityResult UserNotFoundResult()
        {
            return IdentityResult.Failed(
                new IdentityError
                {
                    Code = "UserNotFound",

                    Description =
                        "User account could not be found."
                });
        }
    }
}