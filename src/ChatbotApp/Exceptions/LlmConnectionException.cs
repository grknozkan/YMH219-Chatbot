namespace ChatbotApp.Exceptions;

public sealed class LlmConnectionException : LlmServiceException
{
    public LlmConnectionException(
        string userFriendlyMessage,
        string? technicalMessage = null,
        Exception? innerException = null)
        : base(userFriendlyMessage, technicalMessage, null, innerException)
    {
    }
}
