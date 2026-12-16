namespace ChatbotApp.Models;

public enum ChatRole
{
    System,
    User,
    Assistant
}

public static class ChatRoleExtensions
{
    public static string ToApiRole(this ChatRole role) => role switch
    {
        ChatRole.System => "system",
        ChatRole.User => "user",
        ChatRole.Assistant => "assistant",
        _ => "user"
    };

    public static string ToDisplayName(this ChatRole role) => role switch
    {
        ChatRole.System => "Sistem",
        ChatRole.User => "Sen",
        ChatRole.Assistant => "Asistan",
        _ => "Bilinmeyen"
    };
}
