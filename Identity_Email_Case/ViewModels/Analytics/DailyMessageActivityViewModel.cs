namespace Identity_Email_Case.ViewModels.Analytics
{
    public class DailyMessageActivityViewModel
    {
        public DateTime Date { get; set; }

        public string DayLabel { get; set; }
            = string.Empty;

        public int ReceivedCount { get; set; }

        public int SentCount { get; set; }


        public int TotalCount =>
            ReceivedCount + SentCount;
    }
}