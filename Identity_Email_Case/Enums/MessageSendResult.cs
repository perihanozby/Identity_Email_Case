
namespace Identity_Email_Case.Enums
{
    public enum MessageSendResult
    {
        Success,
        SenderNotFound,
        ReceiverNotFound,
        ReceiverNotVerified,
        CannotSendToSelf,
        InvalidMessage,
        Failed,
        DraftNotFound
    }
}
