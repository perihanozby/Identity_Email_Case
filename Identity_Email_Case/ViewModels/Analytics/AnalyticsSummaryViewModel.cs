namespace Identity_Email_Case.ViewModels.Analytics
{
    public class AnalyticsSummaryViewModel
    {
        public int ReceivedCount { get; set; }

        public int SentCount { get; set; }

        public int ReadCount { get; set; }

        public int UnreadCount { get; set; }

        public int StarredCount { get; set; }

        public int DraftCount { get; set; }

        public int TrashCount { get; set; }


        public int TotalActiveMessages =>
            ReceivedCount + SentCount;


        public double ReadRate =>
            ReceivedCount == 0

                ? 0

                : Math.Round(
                    (double)ReadCount /
                    ReceivedCount * 100,
                    1);


        public double UnreadRate =>
            ReceivedCount == 0

                ? 0

                : Math.Round(
                    (double)UnreadCount /
                    ReceivedCount * 100,
                    1);
    }
}