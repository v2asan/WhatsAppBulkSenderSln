using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace WhatsAppBulkSender.Mobile.Services
{
    public static class PhoneNumberValidator
    {
        public static bool IsValidSriLankanNumber(string number)
        {
            if (string.IsNullOrWhiteSpace(number))
                return false;

            // Remove all non-numeric characters
            string cleaned = Regex.Replace(number, @"[^\d]", "");

            // Check if it's 9 or 10 digits
            if (cleaned.Length == 9)
            {
                // Add leading 0 if 9 digits
                cleaned = "0" + cleaned;
            }
            else if (cleaned.Length != 10)
            {
                return false;
            }

            // Should start with 0
            if (!cleaned.StartsWith("0"))
                return false;

            // Second digit should be 7 (mobile numbers in Sri Lanka)
            if (cleaned[1] != '7')
                return false;

            return true;
        }

        public static string FormatSriLankanNumber(string number)
        {
            string cleaned = Regex.Replace(number, @"[^\d]", "");
            if (cleaned.Length == 9)
            {
                cleaned = "0" + cleaned;
            }
            return cleaned;
        }

        public static string CleanPhoneNumber(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;

            // Remove all non-numeric characters first
            string cleaned = Regex.Replace(input, @"[^\d]", "");

            // Handle +94 prefix - replace with 0
            if (cleaned.StartsWith("94") && cleaned.Length >= 11)
            {
                cleaned = "0" + cleaned.Substring(2);
            }

            return cleaned;
        }
    }
}
