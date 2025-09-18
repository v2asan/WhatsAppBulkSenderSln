using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WhatsAppBulkSender.Mobile.Services.Interfaces
{
    public interface IWhatsAppService
    {
        Task<bool> SendMessage(string phoneNumber, string message);
        Task<bool> SendBulkMessages(List<string> phoneNumbers, string message);
        Task<bool> SendImage(string phoneNumber, string imageUrl, string caption = "");
        Task<bool> SendVideo(string phoneNumber, string videoUrl, string caption = "");
        Task<bool> SendBulkImages(List<string> phoneNumbers, string imageUrl, string caption = "");
        Task<bool> SendBulkVideos(List<string> phoneNumbers, string videoUrl, string caption = "");
        Task<bool> TestConnection();
    }
}
