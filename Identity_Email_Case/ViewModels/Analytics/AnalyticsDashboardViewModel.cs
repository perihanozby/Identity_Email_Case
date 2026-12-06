namespace Identity_Email_Case.ViewModels.Analytics
{
    public class AnalyticsDashboardViewModel
    {
        public string FullName { get; set; }
            = string.Empty;


        public AnalyticsSummaryViewModel Summary
        {
            get;
            set;
        } = new();


        public List<DailyMessageActivityViewModel>
            DailyActivity
        {
            get;
            set;
        } = new();


        public List<CategoryAnalyticsViewModel>
            Categories
        {
            get;
            set;
        } = new();


        public DateTime PeriodStart { get; set; }

        public DateTime PeriodEnd { get; set; }


        public DateTime GeneratedAtUtc { get; set; }


        public int PeriodReceivedCount =>
            DailyActivity.Sum(
                x => x.ReceivedCount);


        public int PeriodSentCount =>
            DailyActivity.Sum(
                x => x.SentCount);


        public int TotalCategoryAssignments =>
            Categories.Sum(
                x => x.MessageCount);
    }
}