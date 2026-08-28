// ThemeSettings.cs
using System;
using System.IO;
using System.Text.Json;

namespace Assassins_Creed_Saveslot_Converter.Setting
{
    public class ThemeSettings
    {
        public string SelectedTheme { get; set; } = "Classic";
    }

    public static class ThemeSettingsManager
    {
        private static readonly string SettingsDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "AC2SaveSlotConverter");

        private static readonly string SettingsPath = Path.Combine(SettingsDir, "themes.json");

        public static ThemeSettings Load()
        {
            try
            {
                if (File.Exists(SettingsPath))
                {
                    var settings = JsonSerializer.Deserialize<ThemeSettings>(File.ReadAllText(SettingsPath));
                    if (settings != null) return settings;
                }
            }
            catch
            {
                // corrupt/missing - fall back to defaults
            }
            return new ThemeSettings();
        }

        public static void Save(ThemeSettings settings)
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