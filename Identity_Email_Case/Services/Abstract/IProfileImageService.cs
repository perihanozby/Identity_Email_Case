using Identity_Email_Case.Models;
using Microsoft.AspNetCore.Http;

namespace Identity_Email_Case.Services.Abstract
{
    public interface IProfileImageService
    {
        Task<ProfileImageUploadResult> UploadAsync(
            IFormFile? file,
            CancellationToken cancellationToken = default);

        void DeleteImage(string? imageUrl);
    }
}