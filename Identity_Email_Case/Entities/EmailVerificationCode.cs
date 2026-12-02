namespace Identity_Email_Case.Entities
{
    public class EmailVerificationCode
    {
        public int EmailVerificationCodeId { get; set; }
        public string UserId { get; set; }=null!;
        public AppUser User { get; set; }= null!;

        public string CodeHash { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime ExpirationDate { get; set; }
        public bool IsUsed { get; set; }
        public int AttemptCount { get; set; }
    }
}
