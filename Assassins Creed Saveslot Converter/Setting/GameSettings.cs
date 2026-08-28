using System;
using System.IO;
using System.Text.Json;

namespace Assassins_Creed_Saveslot_Converter.Settings
{
    public class GameSettings
    {
        public string SelectedGame { get; set; } = "AC2";
    }

    public static class GameSettingsManager
    {
        private static readonly string SettingsDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "AC2SaveSlotConverter");

        private static readonly string SettingsPath = Path.Combine(SettingsDir, "games.json");

        public static GameSettings Load()
        {
            try
            {
                if (File.Exists(SettingsPath))
                {
                    var settings = JsonSerializer.Deserialize<GameSettings>(File.ReadAllText(SettingsPath));
                    if (settings != null) return settings;
                }
            }
            catch
            {
                // corrupt/missing - fall back to defaults
            }
            return new GameSettings();
        }

        public static void Save(GameSettings settings)
        {
            try
            {
                Directory.CreateDirectory(SettingsDir);
                File.WriteAllText(SettingsPath,
                    JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true }));
            }
            catch
            {
                // best-effort
            }
        }
    }
}