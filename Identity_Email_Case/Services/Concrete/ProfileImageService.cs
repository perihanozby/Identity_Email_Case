using Identity_Email_Case.Models;
using Identity_Email_Case.Services.Abstract;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Processing;

namespace Identity_Email_Case.Services.Concrete
{
    public class ProfileImageService : IProfileImageService
    {
        private readonly IWebHostEnvironment _environment;

        private readonly ILogger<ProfileImageService> _logger;

        private const long MaxFileSize = 2 * 1024 * 1024;

        private const int MaxImageDimension = 4096;

        private const long MaxPixelCount = 12_000_000;

        private const int AvatarSize = 512;

        private const string UploadUrlPrefix =
            "/uploads/profiles/";

        private static readonly HashSet<string>
            AllowedExtensions = new(
                StringComparer.OrdinalIgnoreCase)
            {
                ".jpg",
                ".jpeg",
                ".png"
            };

        public ProfileImageService(
            IWebHostEnvironment environment,
            ILogger<ProfileImageService> logger)
        {
            _environment = environment;
            _logger = logger;
        }


        // ==========================================
        // UPLOAD PROFILE IMAGE
        // ==========================================

        public async Task<ProfileImageUploadResult> UploadAsync(
            IFormFile? file,
            CancellationToken cancellationToken = default)
        {
            if (file == null || file.Length == 0)
            {
                return ProfileImageUploadResult.Failure(
                    "Please select a profile photo.");
            }

            if (file.Length > MaxFileSize)
            {
                return ProfileImageUploadResult.Failure(
                    "Profile photo cannot exceed 2 MB.");
            }

            var extension = Path.GetExtension(file.FileName);

            if (!AllowedExtensions.Contains(extension))
            {
                return ProfileImageUploadResult.Failure(
                    "Only JPG, JPEG and PNG images are allowed.");
            }

            string? savedPath = null;

            try
            {
                await using var stream =
                    new MemoryStream();

                await file.CopyToAsync(
                    stream,
                    cancellationToken);

                if (stream.Length > MaxFileSize)
                {
                    return ProfileImageUploadResult.Failure(
                        "Profile photo cannot exceed 2 MB.");
                }

                stream.Position = 0;

                // Detect the actual image format

                var format = await Image.DetectFormatAsync(
                    stream,
                    cancellationToken);

                var isJpeg = string.Equals(
                    format.Name,
                    "JPEG",
                    StringComparison.OrdinalIgnoreCase);

                var isPng = string.Equals(
                    format.Name,
                    "PNG",
                    StringComparison.OrdinalIgnoreCase);

                if (!isJpeg && !isPng)
                {
                    return ProfileImageUploadResult.Failure(
                        "The selected file is not a supported image.");
                }

                if ((isJpeg &&
                    extension.Equals(
                        ".png",
                        StringComparison.OrdinalIgnoreCase)) ||

                    (isPng &&
                    !extension.Equals(
                        ".png",
                        StringComparison.OrdinalIgnoreCase)))
                {
                    return ProfileImageUploadResult.Failure(
                        "Image extension does not match its content.");
                }

                // Check dimensions before decoding

                stream.Position = 0;

                var imageInfo = await Image.IdentifyAsync(
                    stream,
                    cancellationToken);

                if (imageInfo.Width <= 0 ||
                    imageInfo.Height <= 0 ||
                    imageInfo.Width > MaxImageDimension ||
                    imageInfo.Height > MaxImageDimension ||
                    (long)imageInfo.Width * imageInfo.Height
                        > MaxPixelCount)
                {
                    return ProfileImageUploadResult.Failure(
                        "Image dimensions are too large.");
                }

                // Decode only the first frame

                stream.Position = 0;

                var decoderOptions =
                    new SixLabors.ImageSharp.Formats.DecoderOptions
                    {
                        MaxFrames = 1
                    };

                using var image = await Image.LoadAsync(
                    decoderOptions,
                    stream,
                    cancellationToken);

                // Correct orientation and resize

                image.Mutate(x => x

                    .AutoOrient()

                    .Resize(new ResizeOptions
                    {
                        Size = new Size(
                            AvatarSize,
                            AvatarSize),

                        Mode = ResizeMode.Crop,

                        Position = AnchorPositionMode.Center
                    })

                    .BackgroundColor(Color.White));

                // Remove image metadata

                image.Metadata.ExifProfile = null;

                image.Metadata.IccProfile = null;

                image.Metadata.XmpProfile = null;

                image.Metadata.IptcProfile = null;

                // Create upload directory

                var uploadDirectory = Path.Combine(
                    _environment.WebRootPath,
                    "uploads",
                    "profiles");

                Directory.CreateDirectory(uploadDirectory);

                // Generate a unique file name

                var fileName =
                    $"{Guid.NewGuid():N}.jpg";

                savedPath = Path.Combine(
                    uploadDirectory,
                    fileName);

                // Save a newly encoded JPEG

                await using (var outputStream =
                    new FileStream(
                        savedPath,
                        FileMode.CreateNew,
                        FileAccess.Write,
                        FileShare.None))
                {
                    await image.SaveAsJpegAsync(
                        outputStream,
                        new JpegEncoder
                        {
                            Quality = 85,
                            SkipMetadata = true
                        },
                        cancellationToken);
                }

                var imageUrl =
                    UploadUrlPrefix + fileName;

                return ProfileImageUploadResult.Success(
                    imageUrl);
            }
            catch (OperationCanceledException)
            {
                TryDeleteFile(savedPath);

                throw;
            }
            catch (UnknownImageFormatException)
            {
                TryDeleteFile(savedPath);

                return ProfileImageUploadResult.Failure(
                    "The selected file is not a valid image.");
            }
            catch (InvalidImageContentException)
            {
                TryDeleteFile(savedPath);

                return ProfileImageUploadResult.Failure(
                    "The selected image is damaged or invalid.");
            }
            catch (Exception ex)
            {
                TryDeleteFile(savedPath);

                _logger.LogError(
                    ex,
                    "An error occurred while uploading a profile image.");

                return ProfileImageUploadResult.Failure(
                    "Unable to upload the profile photo.");
            }
        }


        // ==========================================
        // DELETE PROFILE IMAGE
        // ==========================================

        public void DeleteImage(string? imageUrl)
        {
            if (string.IsNullOrWhiteSpace(imageUrl))
            {
                return;
            }

            if (!imageUrl.StartsWith(
                UploadUrlPrefix,
                StringComparison.Ordinal))
            {
                return;
            }

            var fileName =
                imageUrl[UploadUrlPrefix.Length..];

            if (fileName.Length != 36 ||
                !fileName.EndsWith(
                    ".jpg",
                    StringComparison.Ordinal))
            {
                return;
            }

            var fileId =
                Path.GetFileNameWithoutExtension(fileName);

            if (!Guid.TryParseExact(
                fileId,
                "N",
                out _))
            {
                return;
            }

            var filePath = Path.Combine(
                _environment.WebRootPath,
                "uploads",
                "profiles",
                fileName);

            TryDeleteFile(filePath);
        }


        // ==========================================
        // HELPER METHOD
        // ==========================================

        private void TryDeleteFile(string? filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                return;
            }

            try
            {
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Unable to delete a profile image.");
            }
        }
    }
}