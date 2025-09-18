using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WhatsAppBulkSender.Mobile.Models
{
    public class AppSettings
    {
        public string ApiProvider { get; set; } = "Whapi.Cloud";
        public string MainMobileNumber { get; set; } = string.Empty;
        public string ApiKey { get; set; } = string.Empty;
        public string ApiSecret { get; set; } = string.Empty;
    }
}
