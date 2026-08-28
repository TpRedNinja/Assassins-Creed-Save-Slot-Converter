using Assassins_Creed_Saveslot_Converter.Converters;
using Assassins_Creed_Saveslot_Converter.Models;
using Assassins_Creed_Saveslot_Converter.Setting;
using Assassins_Creed_Saveslot_Converter.Settings;
using Assassins_Creed_Saveslot_Converter.Updates;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using WinForms = System.Windows.Forms;

namespace Assassins_Creed_Saveslot_Converter
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    
    public partial class MainWindow : Window
    {
        private readonly Dictionary<string, string> _themePaths = new()
        {
            { "Dark", "Themes/DarkTheme.xaml" },
            { "Solarized", "Themes/SolarizedTheme.xaml" },
        };

        private ResourceDictionary? _activeThemeDictionary;
        private ThemeSettings _settings = new();
        private GameSettings _gameSettings = new();
        private AppSettings _appSettings = new();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            _settings = ThemeSettingsManager.Load();
            ApplyTheme(_settings.SelectedTheme);

            foreach (var item in ThemesMenu.Items.OfType<MenuItem>())
                item.IsChecked = item.Header.ToString() == _settings.SelectedTheme;

            _gameSettings = GameSettingsManager.Load();

            foreach (var item in GamesMenu.Items.OfType<MenuItem>())
                item.IsChecked = item.Header.ToString() == _gameSettings.SelectedGame;

            _appSettings = AppSettingsManager.Load();
            this.Topmost = _appSettings.AlwaysOnTop;
            AlwaysOnTopItem.IsChecked = _appSettings.AlwaysOnTop;
            CheckForUpdatesItem.IsChecked = _appSettings.CheckForUpdatesOnStartup;
            AutoUpdateItem.IsChecked = _appSettings.AutoUpdate;
            if (_appSettings.CheckForUpdatesOnStartup)
                _ = RunStartupUpdateCheckAsync();
        }

        private void ApplyTheme(string themeName)
        {
            if (_activeThemeDictionary != null)
                Application.Current.Resources.MergedDictionaries.Remove(_activeThemeDictionary);

            if (themeName != "Classic" && _themePaths.TryGetValue(themeName, out var path))
            {
                _activeThemeDictionary = new ResourceDictionary { Source = new Uri(path, UriKind.Relative) };
                Application.Current.Resources.MergedDictionaries.Add(_activeThemeDictionary);
            }
            else
            {
                _activeThemeDictionary = null; // "Classic" = nothing merged, LightTheme.xaml shows through
            }

            ApplyThemeToOpenWindows();
        }

        private void ThemeMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not MenuItem clicked) return;

            foreach (var item in ThemesMenu.Items.OfType<MenuItem>())
                item.IsChecked = (item == clicked);

            string themeName = clicked.Header.ToString()!;
            ApplyTheme(themeName);

            _settings.SelectedTheme = themeName;
            ThemeSettingsManager.Save(_settings);
        }

        private void GameMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not MenuItem clicked) return;

            foreach (var item in GamesMenu.Items.OfType<MenuItem>())
                item.IsChecked = (item == clicked);

            _gameSettings.SelectedGame = clicked.Header.ToString()!;
            GameSettingsManager.Save(_gameSettings);
        }

        private void AlwaysOnTop_Click(object sender, RoutedEventArgs e)
        {
            _appSettings = AppSettingsManager.Load();
            this.Topmost = _appSettings.AlwaysOnTop;
            AlwaysOnTopItem.IsChecked = _appSettings.AlwaysOnTop;
            RemoveAfterConversionItem.IsChecked = _appSettings.RemoveAfterConversion;
        }

        private void ConvertButton_Click(object sender, RoutedEventArgs e)
        {
            if (FileListBox.Items.Count == 0)
            {
                MessageBox.Show(this, "Add at least one save file first.", "Nothing to convert",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int targetSlot = SlotRadio1.IsChecked == true ? 1 : SlotRadio2.IsChecked == true ? 2 : 3;

            var converter = SaveConverterFactory.GetConverter(_gameSettings.SelectedGame);
            if (converter == null)
            {
                MessageBox.Show(this, $"No converter available for '{_gameSettings.SelectedGame}' yet.", "Unsupported game",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var toConvert = FileListBox.Items.Cast<LoadedSaveFile>().Where(f => f.CurrentSlot != targetSlot).ToList();
            var alreadyAtTarget = FileListBox.Items.Cast<LoadedSaveFile>()
                .Where(f => f.CurrentSlot == targetSlot)
                .Select(f => Path.GetFileName(f.FilePath))
                .ToList();

            if (toConvert.Count == 0)
            {
                MessageBox.Show(this,
                    $"All loaded file(s) are already at Slot {targetSlot} - nothing to do.",
                    "Already at desired slot", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var confirm = MessageBox.Show(this,
                $"This will overwrite {toConvert.Count} file(s) in place with Slot {targetSlot} data. This can't be undone. Continue?",
                "Confirm overwrite", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (confirm != MessageBoxResult.Yes) return;

            int successCount = 0;
            var errors = new System.Text.StringBuilder();

            foreach (var file in toConvert)
            {
                try
                {
                    byte[] data = File.ReadAllBytes(file.FilePath);
                    byte[] converted = converter.ConvertToSlot(data, targetSlot);
                    File.WriteAllBytes(file.FilePath, converted); // overwrite in place
                    successCount++;

                    if (_appSettings.RemoveAfterConversion)
                    {
                        FileListBox.Items.Remove(file);
                    }
                    else
                    {
                        int idx = FileListBox.Items.IndexOf(file);
                        if (idx >= 0)
                            FileListBox.Items[idx] = new LoadedSaveFile(file.FilePath, targetSlot);
                    }
                }
                catch (Exception ex)
                {
                    errors.AppendLine($"{Path.GetFileName(file.FilePath)}: {ex.Message}");
                }
            }

            string summary = $"Converted {successCount} of {toConvert.Count} file(s) to Slot {targetSlot} (overwritten in place).";
            if (alreadyAtTarget.Count > 0)
                summary += $"\n\nSkipped (already Slot {targetSlot}):\n" + string.Join("\n", alreadyAtTarget);
            if (errors.Length > 0)
                summary += "\n\nIssues:\n" + errors;

            MessageBox.Show(this, summary, "Conversion complete", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BrowseButton_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.OpenFileDialog
            {
                Title = "Select save file(s)",
                Filter = "Save files (*.save)|*.save|All files (*.*)|*.*",
                Multiselect = true
            };

            if (dlg.ShowDialog() == true)
                AddFilesToList(dlg.FileNames);
        }

        private void RemoveSelectedButton_Click(object sender, RoutedEventArgs e)
        {
            var selected = FileListBox.SelectedItems.Cast<LoadedSaveFile>().ToList();
            foreach (var item in selected)
                FileListBox.Items.Remove(item);
        }

        private void RemoveAfterConversion_Click(object sender, RoutedEventArgs e)
        {
            _appSettings.RemoveAfterConversion = RemoveAfterConversionItem.IsChecked;
            AppSettingsManager.Save(_appSettings);
        }

        private void FileListBox_Drop(object sender, DragEventArgs e)
        {
            if (!e.Data.GetDataPresent(DataFormats.FileDrop)) return;

            var paths = (string[])e.Data.GetData(DataFormats.FileDrop);
            AddFilesToList(paths);
        }

        private void AddFilesToList(IEnumerable<string> paths)
        {
            var converter = SaveConverterFactory.GetConverter(_gameSettings.SelectedGame);

            foreach (var path in paths)
            {
                bool alreadyLoaded = false;
                foreach (LoadedSaveFile existing in FileListBox.Items)
                {
                    if (existing.FilePath == path) { alreadyLoaded = true; break; }
                }
                if (alreadyLoaded) continue;

                int currentSlot = -1;
                try
                {
                    byte[] data = File.ReadAllBytes(path);
                    if (converter != null && converter.IsSupportedFormat(data))
                        currentSlot = converter.GetCurrentSlot(data);
                }
                catch
                {
                    // leave currentSlot as -1 if the file can't be read
                }

                FileListBox.Items.Add(new LoadedSaveFile(path, currentSlot));
            }
        }

        private void ApplyThemeToOpenWindows()
        {
            foreach (Window w in Application.Current.Windows)
            {
                try
                {
                    w.SetResourceReference(Window.BackgroundProperty, "WindowBackground");
                    w.SetResourceReference(Window.ForegroundProperty, "WindowForeground");
                }
                catch
                {
                    // ignore failures on individual windows
                }
            }
        }

        private void FileListBox_DragEnter(object sender, DragEventArgs e)
        {
            e.Effects = e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None;
            e.Handled = true;
        }

        private void CheckForUpdatesOnStartup_Click(object sender, RoutedEventArgs e)
        {
            _appSettings.CheckForUpdatesOnStartup = CheckForUpdatesItem.IsChecked;
            AppSettingsManager.Save(_appSettings);
        }

        private void AutoUpdate_Click(object sender, RoutedEventArgs e)
        {
            _appSettings.AutoUpdate = AutoUpdateItem.IsChecked;
            AppSettingsManager.Save(_appSettings);
        }

        private async Task RunStartupUpdateCheckAsync()
        {
            var release = await UpdateChecker.CheckForUpdateAsync();
            if (release == null) return;

            string latestVersion = release.TagName.TrimStart('v', 'V');

            if (_appSettings.AutoUpdate)
            {
                var notifyWindow = new UpdateNotificationWindow(latestVersion) { Owner = this };
                notifyWindow.ShowDialog();

                if (notifyWindow.ProceedWithUpdate)
                    await UpdateInstaller.InstallUpdateAsync(release, this);
            }
            else
            {
                var result = MessageBox.Show(this,
                    $"Version {latestVersion} is available (you're on {UpdateChecker.CurrentVersion}).\n\nOpen the releases page to download it?",
                    "Update available", MessageBoxButton.YesNo, MessageBoxImage.Information);

                if (result == MessageBoxResult.Yes)
                    Process.Start(new ProcessStartInfo(release.HtmlUrl) { UseShellExecute = true });
            }
        }
    }
}