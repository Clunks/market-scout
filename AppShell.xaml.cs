namespace MarketScout
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
        }

        private async void Shell_Loaded(object sender, EventArgs e)
        {
            if (Util.PermissionLocation != PermissionStatus.Granted) Util.PermissionLocation = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
            if (Util.PermissionPhone != PermissionStatus.Granted) Util.PermissionPhone = await Permissions.RequestAsync<Permissions.Phone>();
            if (Util.PermissionNotification != PermissionStatus.Granted) Util.PermissionNotification = await Permissions.RequestAsync<Permissions.PostNotifications>();
        }
    }
}
