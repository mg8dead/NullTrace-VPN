namespace VPN_APP
{
    public partial class MainPage : ContentPage
    {
        private bool _isConnected = false;
        private System.Diagnostics.Stopwatch _connectionTimer;
        private IDispatcherTimer _updateTimer;

        public MainPage()
        {
            InitializeComponent();
            _connectionTimer = new System.Diagnostics.Stopwatch();
            _updateTimer = Dispatcher.CreateTimer();
            _updateTimer.Interval = TimeSpan.FromSeconds(1);
            _updateTimer.Tick += OnTimerTick;
            UpdateUI();
        }

        private void OnTimerTick(object sender, EventArgs e)
        {
            if (_isConnected && _connectionTimer.IsRunning)
            {
                TimeLabel.Text = _connectionTimer.Elapsed.ToString(@"mm\:ss");
            }
            else
            {
                _updateTimer?.Stop();
            }
        }

        private void OnConnectButtonClicked(object sender, EventArgs e)
        {
            _isConnected = !_isConnected;
            
            if (_isConnected)
            {
                _connectionTimer.Start();
                StatusLabel.Text = "Подключено";
                StatusLabel.TextColor = Color.FromArgb("#8B5CF6");
                ConnectButton.Text = "●";
                ConnectButton.TextColor = Color.FromArgb("#8B5CF6");
                ServerLabel.Text = "Сервер #1";
                IpLabel.Text = "192.168.1.1";
                
                // Start updating timer
                _updateTimer.Start();
            }
            else
            {
                _connectionTimer.Stop();
                _connectionTimer.Reset();
                _updateTimer?.Stop();
                StatusLabel.Text = "Отключено";
                StatusLabel.TextColor = Color.FromArgb("#9CA3AF");
                ConnectButton.Text = "●";
                ConnectButton.TextColor = Color.FromArgb("#8B5CF6");
                ServerLabel.Text = "Не выбран";
                IpLabel.Text = "---";
                TimeLabel.Text = "00:00";
            }
            
            UpdateUI();
        }

        private void OnSelectServerClicked(object sender, EventArgs e)
        {
            // TODO: Implement server selection
            DisplayAlert("Серверы", "Выбор сервера будет реализован позже", "OK");
        }

        private void OnSettingsClicked(object sender, EventArgs e)
        {
            // TODO: Implement settings
            DisplayAlert("Настройки", "Настройки будут реализованы позже", "OK");
        }

        private void UpdateUI()
        {
            // Update connection status indicator
            // This can be expanded with animations
        }
    }
}
