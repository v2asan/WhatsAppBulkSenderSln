namespace WhatsAppBulkSender.Mobile
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute("sendmessage", typeof(Views.SendMessagePage));
            Routing.RegisterRoute("settings", typeof(Views.SettingsPage));
        }
    }
}
