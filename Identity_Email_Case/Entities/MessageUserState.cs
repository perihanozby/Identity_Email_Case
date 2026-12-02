namespace Identity_Email_Case.Entities
{
    public class MessageUserState
    {
        public int MessageUserStateId { get; set; }
        public int MessageId { get; set; }
        public Message Message { get; set; } = null!;

        public string UserId { get; set; } = null!;
        public AppUser User { get; set; } = null!;

        public bool IsRead { get; set; }
        public bool IsStarred { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsPermanentlyDeleted { get; set; }

        public DateTime? DeletedDate { get; set; }


    }
}
