using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using WhatsAppBulkSender.Mobile.Services;
using WhatsAppBulkSender.Mobile.Services.Interfaces;
using WhatsAppBulkSender.Mobile.ViewModels;
using WhatsAppBulkSender.Mobile.Views;

namespace WhatsAppBulkSender.Mobile
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit() // Chain this correctly
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            //builder.Services.AddMauiBlazorWebView();//Blazor Hybrid

#if DEBUG
            builder.Logging.AddDebug();

            builder.Services.AddLogging(logging =>
            {
                logging.AddDebug();
            });
#endif
            // Register Services
            builder.Services.AddSingleton<IContactService, ContactService>();
            builder.Services.AddSingleton<IExcelService, ExcelService>();
            builder.Services.AddSingleton<SettingsService>();

            // Register ViewModels
            builder.Services.AddSingleton<MainViewModel>();
            builder.Services.AddTransient<SendMessageViewModel>();
            builder.Services.AddTransient<SettingsViewModel>();

            // Register Views
            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddTransient<SendMessagePage>();
            builder.Services.AddTransient<SettingsPage>();
            return builder.Build();
        }
    }
}
