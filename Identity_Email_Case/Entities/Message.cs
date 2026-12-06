namespace Identity_Email_Case.Entities
{
    public class Message
    {
        public int MessageId { get; set; }
        public string Subject { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public DateTime? SendDate { get; set; }

        public string SenderId { get; set; }=null!;
        public AppUser Sender { get; set; }=null!;

        public string? ReceiverId { get; set; } 
        public AppUser? Receiver { get; set; } 

        public bool IsDraft { get; set; }
        public string? DraftReceiverEmail { get; set; }

        public DateTime? DraftUpdatedDate { get; set; }
    }
}
