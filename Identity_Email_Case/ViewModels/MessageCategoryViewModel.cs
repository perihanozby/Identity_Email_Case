namespace Identity_Email_Case.ViewModels
{
    public class MessageCategoryViewModel
    {
        public int CategoryId { get; set; }

        public string CategoryName { get; set; } = string.Empty;

        public string Color { get; set; } = string.Empty;

        public bool IsAssigned { get; set; }
    }
}