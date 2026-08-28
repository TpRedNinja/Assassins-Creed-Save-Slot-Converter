using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace Assassins_Creed_Saveslot_Converter.Updates
{
    public static class UpdateChecker
    {
        private const string ApiUrl = "https://api.github.com/repos/TpRedNinja/Assassins-Creed-Save-Slot-Converter/releases/latest";

        // Bump this to match the tag name of each GitHub release you publish (e.g. "1.0.1")
        public const string CurrentVersion = "1.0.0";

        public static async Task<GitHubRelease?> CheckForUpdateAsync()
        {
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                using var client = new HttpClient();
                client.DefaultRequestHeaders.UserAgent.ParseAdd("AC2SaveSlotConverter-UpdateChecker");

                string json = await client.GetStringAsync(ApiUrl);
                var release = JsonSerializer.Deserialize<GitHubRelease>(json);
                if (release == null) return null;

                string latestVersion = release.TagName.TrimStart('v', 'V');
                return latestVersion != CurrentVersion ? release : null;
            }
            catch
            {
                return null; // no internet, GitHub rate-limited us, etc. - fail quietly
            }
        }
    }
}