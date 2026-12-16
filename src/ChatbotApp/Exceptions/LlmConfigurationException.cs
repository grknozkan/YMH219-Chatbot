namespace ChatbotApp.Exceptions;

public sealed class LlmConfigurationException : LlmServiceException
{
    public LlmConfigurationException(string userFriendlyMessage)
        : base(userFriendlyMessage)
    {
    }
}
