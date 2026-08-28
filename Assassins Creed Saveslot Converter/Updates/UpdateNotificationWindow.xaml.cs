using System;
using System.Windows;
using System.Windows.Threading;

namespace Assassins_Creed_Saveslot_Converter.Updates
{
    public partial class UpdateNotificationWindow : Window
    {
        private int _secondsLeft = 10;
        private readonly string _versionLabel;
        private readonly DispatcherTimer _timer;

        public bool ProceedWithUpdate { get; private set; } = true;

        public UpdateNotificationWindow(string versionLabel)
        {
            InitializeComponent();
            _versionLabel = versionLabel;
            RefreshMessage();

            _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            _timer.Tick += Timer_Tick;
            _timer.Start();
        }

        private void RefreshMessage()
        {
            MessageText.Text =
                $"Update {_versionLabel} will be downloaded and installed in {_secondsLeft} second(s).\n" +
                "Click Cancel to skip this update.";
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            _secondsLeft--;
            if (_secondsLeft <= 0)
            {
                _timer.Stop();
                ProceedWithUpdate = true;
                Close();
                return;
            }
            RefreshMessage();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            _timer.Stop();
            ProceedWithUpdate = false;
            Close();
        }
    }
}