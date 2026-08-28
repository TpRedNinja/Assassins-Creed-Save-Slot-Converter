using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows;

namespace Assassins_Creed_Saveslot_Converter.Updates
{
    public static class UpdateInstaller
    {
        public static async Task InstallUpdateAsync(GitHubRelease release, Window owner)
        {
            var zipAsset = release.Assets.FirstOrDefault(a => a.Name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase));
            if (zipAsset == null)
            {
                MessageBox.Show(owner, "Couldn't find a downloadable zip in the latest release.", "Update failed",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                string tempZip = Path.Combine(Path.GetTempPath(), "AC2SaveSlotConverter_update.zip");
                string tempExtractDir = Path.Combine(Path.GetTempPath(), "AC2SaveSlotConverter_update_extracted");

                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.UserAgent.ParseAdd("AC2SaveSlotConverter-Updater");
                    byte[] data = await client.GetByteArrayAsync(zipAsset.BrowserDownloadUrl);
                    File.WriteAllBytes(tempZip, data);
                }

                if (Directory.Exists(tempExtractDir))
                    Directory.Delete(tempExtractDir, true);
                ZipFile.ExtractToDirectory(tempZip, tempExtractDir);

                string appDir = AppDomain.CurrentDomain.BaseDirectory;
                string exeName = Process.GetCurrentProcess().MainModule.FileName;
                string batchPath = Path.Combine(Path.GetTempPath(), "AC2SaveSlotConverter_update.bat");

                string batchContents =
                    "@echo off\r\n" +
                    "timeout /t 2 /nobreak > NUL\r\n" +
                    $"xcopy \"{tempExtractDir}\\*\" \"{appDir}\" /E /Y /I\r\n" +
                    $"start \"\" \"{exeName}\"\r\n" +
                    "del \"%~f0\"\r\n";

                File.WriteAllText(batchPath, batchContents);

                Process.Start(new ProcessStartInfo
                {
                    FileName = batchPath,
                    WindowStyle = ProcessWindowStyle.Hidden,
                    UseShellExecute = true
                });

                Application.Current.Shutdown();
            }
            catch (Exception ex)
            {
                MessageBox.Show(owner, $"Update failed: {ex.Message}", "Update failed",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}