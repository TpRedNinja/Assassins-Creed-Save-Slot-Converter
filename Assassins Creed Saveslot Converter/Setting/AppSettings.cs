using System;
using System.IO;
using System.Text.Json;

namespace Assassins_Creed_Saveslot_Converter.Settings
{
    public class AppSettings
    {
        public bool AlwaysOnTop { get; set; } = false;
        public bool RemoveAfterConversion { get; set; } = true;
        public bool CheckForUpdatesOnStartup { get; set; } = true;
        public bool AutoUpdate { get; set; } = false;
    }

    public static class AppSettingsManager
    {
        private static readonly string SettingsDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "JsonFiles");

        private static readonly string SettingsPath = Path.Combine(SettingsDir, "settings.json");

        public static AppSettings Load()
        {
            try
            {
                if (File.Exists(SettingsPath))
                {
                    var settings = JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(SettingsPath));
                    if (settings != null) return settings;
                }
            }
            catch
            {
                // corrupt/missing - fall back to defaults
            }
            return new AppSettings();
        }

        public static void Save(AppSettings settings)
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