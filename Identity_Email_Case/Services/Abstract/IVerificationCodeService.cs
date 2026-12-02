namespace Identity_Email_Case.Services.Abstract
{
    public interface IVerificationCodeService
    {
        string GenerateCode();

        string HashCode(string userId, string code);

        bool VerifyHash(
            string userId,
            string code,
            string storedHash);
    }
}
