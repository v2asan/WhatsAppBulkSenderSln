using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WhatsAppBulkSender.Mobile.Services.Interfaces;

namespace WhatsAppBulkSender.Mobile.Services
{
    public class WhapiCloudService : IWhatsAppService, IDisposable
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly string _baseUrl = "https://gate.whapi.cloud/";

        public WhapiCloudService(string apiKey)
        {
            _apiKey = apiKey;
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");
            _httpClient.DefaultRequestHeaders.Add("accept", "application/json");
        }

        public async Task<bool> SendMessage(string phoneNumber, string message)
        {
            try
            {
                var payload = new
                {
                    to = FormatPhoneNumber(phoneNumber),
                    body = message,
                    typing_time = 0
                };

                var json = JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_baseUrl}messages/text", content);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error sending message: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> SendBulkMessages(List<string> phoneNumbers, string message)
        {
            var tasks = phoneNumbers.Select(number => SendMessage(number, message));
            var results = await Task.WhenAll(tasks);
            return results.All(r => r);
        }

        public async Task<bool> SendImage(string phoneNumber, string imageUrl, string caption = "")
        {
            try
            {
                var payload = new
                {
                    to = FormatPhoneNumber(phoneNumber),
                    caption = caption,
                    media = imageUrl
                };

                var json = JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_baseUrl}messages/image", content);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error sending image: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> SendVideo(string phoneNumber, string videoUrl, string caption = "")
        {
            try
            {
                var payload = new
                {
                    to = FormatPhoneNumber(phoneNumber),
                    caption = caption,
                    media = videoUrl
                };

                var json = JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_baseUrl}messages/video", content);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error sending video: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> SendBulkImages(List<string> phoneNumbers, string imageUrl, string caption = "")
        {
            var tasks = phoneNumbers.Select(number => SendImage(number, imageUrl, caption));
            var results = await Task.WhenAll(tasks);
            return results.All(r => r);
        }

        public async Task<bool> SendBulkVideos(List<string> phoneNumbers, string videoUrl, string caption = "")
        {
            var tasks = phoneNumbers.Select(number => SendVideo(number, videoUrl, caption));
            var results = await Task.WhenAll(tasks);
            return results.All(r => r);
        }

        public async Task<bool> TestConnection()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_baseUrl}health?wakeup=true&channel_type=web");
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        private string FormatPhoneNumber(string phoneNumber)
        {
            if (phoneNumber.StartsWith("0"))
                phoneNumber = "94" + phoneNumber.Substring(1);
            return phoneNumber;
        }

        public void Dispose()
        {
            _httpClient?.Dispose();
        }
    }
}
