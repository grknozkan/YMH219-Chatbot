namespace ChatbotApp.Exceptions;

public sealed class ChatHistoryStorageException : Exception
{
    public ChatHistoryStorageException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}
