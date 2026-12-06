namespace Identity_Email_Case.ViewModels.Analytics
{
    public class CategoryAnalyticsViewModel
    {
        public int CategoryId { get; set; }

        public string CategoryName { get; set; }
            = string.Empty;

        public string Color { get; set; }
            = string.Empty;

        public int MessageCount { get; set; }

        public double Percentage { get; set; }
    }
}