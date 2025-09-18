using WhatsAppBulkSender.Mobile.ViewModels;

namespace WhatsAppBulkSender.Mobile.Views;

public partial class SendMessagePage : ContentPage
{
    public SendMessagePage(SendMessageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}