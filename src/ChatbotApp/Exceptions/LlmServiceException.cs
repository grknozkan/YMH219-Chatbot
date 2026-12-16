using System.Net;

namespace ChatbotApp.Exceptions;

public class LlmServiceException : Exception
{
    public HttpStatusCode? StatusCode { get; }
    public string UserFriendlyMessage { get; }

    public LlmServiceException(
        string userFriendlyMessage,
        string? technicalMessage = null,
        HttpStatusCode? statusCode = null,
        Exception? innerException = null)
        : base(technicalMessage ?? userFriendlyMessage, innerException)
    {
        UserFriendlyMessage = userFriendlyMessage;
        StatusCode = statusCode;
    }
}
