namespace Identity_Email_Case.Entities
{
    public class MessageCategory
    {
        public int MessageCategoryId { get; set; }
        public int MessageUserStateId { get; set; }
        public MessageUserState MessageUserState { get; set; } = null!;

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
    }
}
