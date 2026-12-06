namespace Identity_Email_Case.ViewModels
{
    public class DraftListViewModel
    {
        public string SearchTerm { get; set; }
            = string.Empty;

        public int TotalCount { get; set; }

        public List<DraftListItemViewModel> Drafts
        { get; set; } = new();
    }
}