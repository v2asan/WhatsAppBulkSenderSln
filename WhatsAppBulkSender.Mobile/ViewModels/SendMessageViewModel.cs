using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WhatsAppBulkSender.Mobile.Services;
using WhatsAppBulkSender.Mobile.Services.Interfaces;

namespace WhatsAppBulkSender.Mobile.ViewModels
{
    [QueryProperty(nameof(ContactCount), "count")]
    public partial class SendMessageViewModel : BaseViewModel
    {
        private readonly IWhatsAppService _whatsAppService;
        private readonly SettingsService _settingsService;

        [ObservableProperty]
        string contactCount = "0";

        [ObservableProperty]
        string messageType = "Text";

        [ObservableProperty]
        string messageText = string.Empty;

        [ObservableProperty]
        string mediaUrl = string.Empty;

        [ObservableProperty]
        string caption = string.Empty;

        [ObservableProperty]
        bool isTextMessage = true;

        [ObservableProperty]
        bool isMediaMessage = false;

        [ObservableProperty]
        int characterCount = 0;

        public List<string> MessageTypes { get; } = new List<string> { "Text", "Image", "Video" };

        public SendMessageViewModel(SettingsService settingsService)
        {
            _settingsService = settingsService;
            Title = "Send Message";
        }

        partial void OnMessageTypeChanged(string value)
        {
            IsTextMessage = value == "Text";
            IsMediaMessage = !IsTextMessage;
            UpdateCharacterCount();
        }

        partial void OnMessageTextChanged(string value)
        {
            UpdateCharacterCount();
        }

        partial void OnCaptionChanged(string value)
        {
            UpdateCharacterCount();
        }

        private void UpdateCharacterCount()
        {
            if (IsTextMessage)
            {
                CharacterCount = MessageText?.Length ?? 0;
            }
            else
            {
                CharacterCount = Caption?.Length ?? 0;
            }
        }

        [RelayCommand]
        public async Task SendMessage()
        {
            if (IsBusy) return;

            // Validation
            if (IsTextMessage && string.IsNullOrWhiteSpace(MessageText))
            {
                await Shell.Current.DisplayAlert("Empty Message", "Please enter a message.", "OK");
                return;
            }

            if (IsMediaMessage && string.IsNullOrWhiteSpace(MediaUrl))
            {
                await Shell.Current.DisplayAlert("Empty URL", "Please enter a media URL.", "OK");
                return;
            }

            try
            {
                IsBusy = true;

                // Load settings and create service
                var settings = await _settingsService.LoadSettingsAsync();

                if (string.IsNullOrEmpty(settings.ApiKey))
                {
                    await Shell.Current.DisplayAlert("Settings Required", "Please configure your API settings first.", "OK");
                    await Shell.Current.GoToAsync("settings");
                    return;
                }

                var whatsAppService = new WhapiCloudService(settings.ApiKey);

                // Get selected phone numbers from the previous page
                var mainViewModel = Shell.Current.BindingContext as MainViewModel;
                var phoneNumbers = mainViewModel?.GetSelectedPhoneNumbers() ?? new List<string>();

                if (!phoneNumbers.Any())
                {
                    await Shell.Current.DisplayAlert("No Recipients", "No phone numbers selected.", "OK");
                    return;
                }

                bool success = false;

                // Send messages based on type
                switch (MessageType)
                {
                    case "Text":
                        success = await whatsAppService.SendBulkMessages(phoneNumbers, MessageText);
                        break;
                    case "Image":
                        success = await whatsAppService.SendBulkImages(phoneNumbers, MediaUrl, Caption);
                        break;
                    case "Video":
                        success = await whatsAppService.SendBulkVideos(phoneNumbers, MediaUrl, Caption);
                        break;
                }

                if (success)
                {
                    await Shell.Current.DisplayAlert("Success",
                        $"{MessageType} message sent successfully to {phoneNumbers.Count} numbers!",
                        "OK");

                    // Clear the form
                    MessageText = string.Empty;
                    MediaUrl = string.Empty;
                    Caption = string.Empty;

                    // Go back to main page
                    await Shell.Current.GoToAsync("..");
                }
                else
                {
                    await Shell.Current.DisplayAlert("Partial Success",
                        "Some messages failed to send. Please check your settings and try again.",
                        "OK");
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error",
                    $"Error sending messages: {ex.Message}",
                    "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        public async Task TestConnection()
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;

                var settings = await _settingsService.LoadSettingsAsync();

                if (string.IsNullOrEmpty(settings.ApiKey))
                {
                    await Shell.Current.DisplayAlert("Settings Required", "Please configure your API settings first.", "OK");
                    return;
                }

                var whatsAppService = new WhapiCloudService(settings.ApiKey);
                var isConnected = await whatsAppService.TestConnection();

                if (isConnected)
                {
                    await Shell.Current.DisplayAlert("Success", "Connection successful! API is working correctly.", "OK");
                }
                else
                {
                    await Shell.Current.DisplayAlert("Failed", "Connection failed. Please check your settings and API credentials.", "OK");
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"Connection test failed: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
