namespace ChatbotApp.Models;

public enum AppStatus
{
    Ready,
    Connecting,
    WaitingResponse,
    Connected,
    Error,
    Cancelled
}
