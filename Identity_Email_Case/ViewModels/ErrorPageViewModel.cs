namespace Identity_Email_Case.ViewModels
{
    public class ErrorPageViewModel
    {
        public int StatusCode { get; set; }

        public string Title { get; set; }
            = string.Empty;

        public string Description { get; set; }
            = string.Empty;

        public string Icon { get; set; }
            = string.Empty;

        public string? RequestId { get; set; }

        public bool IsAuthenticated { get; set; }
    }
}