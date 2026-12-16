using ChatbotApp.Models;

namespace ChatbotApp.Services.Interfaces;

public interface ISettingsStorageService
{
    string LocalSettingsPath { get; }
    ChatSettings LoadSettings();
    void SaveSettings(ChatSettings settings);
}
