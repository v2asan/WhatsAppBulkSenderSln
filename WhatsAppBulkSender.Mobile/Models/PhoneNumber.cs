using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WhatsAppBulkSender.Mobile.Models
{
    public partial class PhoneNumber : ObservableObject
    {
        [ObservableProperty]
        private string number = string.Empty;

        [ObservableProperty]
        private string originalValue = string.Empty;

        [ObservableProperty]
        private string contactName = string.Empty;

        [ObservableProperty]
        private bool isSelected = false;

        public PhoneNumber()
        {
        }

        public PhoneNumber(string number, string contactName, string originalValue = "")
        {
            Number = number;
            ContactName = contactName;
            OriginalValue = string.IsNullOrEmpty(originalValue) ? number : originalValue;
        }
    }
}
