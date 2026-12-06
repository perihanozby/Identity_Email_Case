namespace Identity_Email_Case.Models
{
    public class ProfileImageUploadResult
    {
        public bool Succeeded { get; set; }

        public string? ImageUrl { get; set; }

        public string? ErrorMessage { get; set; }

        public static ProfileImageUploadResult Success(
            string imageUrl)
        {
            return new ProfileImageUploadResult
            {
                Succeeded = true,
                ImageUrl = imageUrl
            };
        }

        public static ProfileImageUploadResult Failure(
            string errorMessage)
        {
            return new ProfileImageUploadResult
            {
                Succeeded = false,
                ErrorMessage = errorMessage
            };
        }
    }
}