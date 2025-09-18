using CommunityToolkit.Mvvm.ComponentModel;
using DocumentFormat.OpenXml.Office2010.Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WhatsAppBulkSender.Mobile.Models
{
    public partial class Contact : ObservableObject
    {
        [ObservableProperty]
        private string id = string.Empty;

        [ObservableProperty]
        private string displayName = string.Empty;

        [ObservableProperty]
        private string phoneNumber = string.Empty;

        [ObservableProperty]
        private string originalPhoneNumber = string.Empty;

        [ObservableProperty]
        private bool isSelected = false;

        [ObservableProperty]
        private bool isValid = false;

        public Contact()
        {
        }

        public Contact(string id, string displayName, string phoneNumber)
        {
            Id = id;
            DisplayName = displayName;
            OriginalPhoneNumber = phoneNumber;
            PhoneNumber = phoneNumber;
        }
    }
}
