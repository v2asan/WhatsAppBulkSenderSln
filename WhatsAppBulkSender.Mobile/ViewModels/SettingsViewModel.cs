using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using UIKit;
using WhatsAppBulkSender.Mobile.Models;
using WhatsAppBulkSender.Mobile.Services;

namespace WhatsAppBulkSender.Mobile.ViewModels
{
    public partial class SettingsViewModel : BaseViewModel
    {
        private readonly SettingsService _settingsService;

        [ObservableProperty]
        string apiProvider = "Whapi.Cloud";

        [ObservableProperty]
        string mainMobileNumber = string.Empty;

        [ObservableProperty]
        string apiKey = string.Empty;

        [ObservableProperty]
        string apiSecret = string.Empty;

        public List<string> ApiProviders { get; } = new List<string>
        {
            "Whapi.Cloud",
            "Wassenger",
            "Maytapi"
        };

        public SettingsViewModel(SettingsService settingsService)
        {
            _settingsService = settingsService;
            Title = "Settings";
        }

        [RelayCommand]
        public async Task LoadSettings()
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;
                var settings = await _settingsService.LoadSettingsAsync();

                ApiProvider = settings.ApiProvider;
                MainMobileNumber = settings.MainMobileNumber;
                ApiKey = settings.ApiKey;
                ApiSecret = settings.ApiSecret;
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"Error loading settings: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        public async Task SaveSettings()
        {
            if (IsBusy) return;

            // Validation
            if (string.IsNullOrWhiteSpace(MainMobileNumber))
            {
                await Shell.Current.DisplayAlert("Required Field", "Please enter your main mobile number.", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(ApiKey))
            {
                await Shell.Current.DisplayAlert("Required Field", "Please enter your API key.", "OK");
                return;
            }

            try
            {
                IsBusy = true;

                var settings = new AppSettings
                {
                    ApiProvider = ApiProvider,
                    MainMobileNumber = MainMobileNumber.Trim(),
                    ApiKey = ApiKey.Trim(),
                    ApiSecret = ApiSecret.Trim()
                };

                await _settingsService.SaveSettingsAsync(settings);

                await Shell.Current.DisplayAlert("Success", "Settings saved successfully!", "OK");
                await Shell.Current.GoToAsync("..");
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"Error saving settings: {ex.Message}", "OK");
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

            if (string.IsNullOrWhiteSpace(ApiKey))
            {
                await Shell.Current.DisplayAlert("Required Field", "Please enter your API key first.", "OK");
                return;
            }

            try
            {
                IsBusy = true;

                var whatsAppService = new WhapiCloudService(ApiKey.Trim());
                var isConnected = await whatsAppService.TestConnection();

                if (isConnected)
                {
                    await Shell.Current.DisplayAlert("Success", "Connection successful! API is working correctly.", "OK");
                }
                else
                {
                    await Shell.Current.DisplayAlert("Failed", "Connection failed. Please check your API credentials.", "OK");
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
