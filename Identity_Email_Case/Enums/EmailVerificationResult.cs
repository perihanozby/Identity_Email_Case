
namespace Identity_Email_Case.Enums
{
    public enum EmailVerificationResult
    {
        Success,
        UserNotFound,
        AlreadyVerified,
        CodeNotFound,
        CodeExpired,
        CodeAlreadyUsed,
        InvalidCode,
        MaxAttemptsExceeded,
        Failed
    }
}
