using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WhatsAppBulkSender.Mobile.Services.Interfaces;
//using Microsoft.Maui.Essentials;
using WhatsAppBulkSender.Mobile.Models;
using Contact = WhatsAppBulkSender.Mobile.Models.Contact;
#if ANDROID
using Android.Provider;
using AndroidX.Core.App;
using AndroidX.Core.Content;
using Android;
using Android.Content;
using Android.Database;
#endif

#if IOS
using Contacts;
using Foundation;
#endif
namespace WhatsAppBulkSender.Mobile.Services
{
    public class ContactService : IContactService
    {
        public async Task<bool> RequestContactPermissionAsync()
        {
            try
            {
                var status = await Permissions.RequestAsync<Permissions.ContactsRead>();
                return status == PermissionStatus.Granted;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error requesting contact permission: {ex.Message}");
                return false;
            }
        }

        public async Task<List<Contact>> GetContactsAsync()
        {
            var contacts = new List<Contact>();

            try
            {
                var hasPermission = await RequestContactPermissionAsync();
                if (!hasPermission)
                {
                    return contacts;
                }

#if ANDROID
                contacts = await GetAndroidContactsAsync();
#elif IOS
                contacts = await GetIOSContactsAsync();
#else
                // For other platforms, return empty list or mock data
                contacts = GetMockContacts();
#endif
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting contacts: {ex.Message}");
            }

            return contacts;
        }

#if ANDROID
        private async Task<List<Contact>> GetAndroidContactsAsync()
        {
            var contacts = new List<Contact>();

            await Task.Run(() =>
            {
                try
                {
                    var context = Platform.CurrentActivity ?? Android.App.Application.Context;
                    var contentResolver = context.ContentResolver;

                    var cursor = contentResolver.Query(
                        ContactsContract.CommonDataKinds.Phone.ContentUri,
                        new string[] {
                            ContactsContract.CommonDataKinds.Phone.InterfaceConsts.ContactId,
                            ContactsContract.CommonDataKinds.Phone.InterfaceConsts.DisplayName,
                            ContactsContract.CommonDataKinds.Phone.Number
                        },
                        null, null, ContactsContract.CommonDataKinds.Phone.InterfaceConsts.DisplayName);

                    if (cursor != null && cursor.MoveToFirst())
                    {
                        do
                        {
                            var contactId = cursor.GetString(cursor.GetColumnIndex(ContactsContract.CommonDataKinds.Phone.InterfaceConsts.ContactId));
                            var displayName = cursor.GetString(cursor.GetColumnIndex(ContactsContract.CommonDataKinds.Phone.InterfaceConsts.DisplayName));
                            var phoneNumber = cursor.GetString(cursor.GetColumnIndex(ContactsContract.CommonDataKinds.Phone.Number));

                            if (!string.IsNullOrEmpty(phoneNumber) && !string.IsNullOrEmpty(displayName))
                            {
                                var cleanedNumber = PhoneNumberValidator.CleanPhoneNumber(phoneNumber);
                                if (!string.IsNullOrEmpty(cleanedNumber))
                                {
                                    var contact = new Contact(contactId, displayName, cleanedNumber)
                                    {
                                        OriginalPhoneNumber = phoneNumber,
                                        IsValid = PhoneNumberValidator.IsValidSriLankanNumber(cleanedNumber)
                                    };

                                    if (contact.IsValid)
                                    {
                                        contact.PhoneNumber = PhoneNumberValidator.FormatSriLankanNumber(cleanedNumber);
                                    }

                                    contacts.Add(contact);
                                }
                            }
                        } while (cursor.MoveToNext());

                        cursor.Close();
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error reading Android contacts: {ex.Message}");
                }
            });

            return contacts.GroupBy(c => c.PhoneNumber)
                          .Select(g => g.First())
                          .OrderBy(c => c.DisplayName)
                          .ToList();
        }
#endif

#if IOS
        private async Task<List<Contact>> GetIOSContactsAsync()
        {
            var contacts = new List<Contact>();

            await Task.Run(() =>
            {
                try
                {
                    var store = new CNContactStore();
                    var fetchRequest = new CNContactFetchRequest(new[] { 
                        CNContactKey.GivenName, 
                        CNContactKey.FamilyName, 
                        CNContactKey.PhoneNumbers 
                    });

                    store.EnumerateContacts(fetchRequest, out var error, (CNContact contact, ref bool stop) =>
                    {
                        if (contact.PhoneNumbers.Length > 0)
                        {
                            var displayName = $"{contact.GivenName} {contact.FamilyName}".Trim();

                            foreach (var phoneNumber in contact.PhoneNumbers)
                            {
                                var number = phoneNumber.Value.StringValue;
                                var cleanedNumber = PhoneNumberValidator.CleanPhoneNumber(number);

                                if (!string.IsNullOrEmpty(cleanedNumber))
                                {
                                    var contactItem = new Contact(contact.Identifier, displayName, cleanedNumber)
                                    {
                                        OriginalPhoneNumber = number,
                                        IsValid = PhoneNumberValidator.IsValidSriLankanNumber(cleanedNumber)
                                    };

                                    if (contactItem.IsValid)
                                    {
                                        contactItem.PhoneNumber = PhoneNumberValidator.FormatSriLankanNumber(cleanedNumber);
                                    }

                                    contacts.Add(contactItem);
                                }
                            }
                        }
                        // Remove 'return true;' to fix CS8030, as the delegate is void-returning.
                    });
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error reading iOS contacts: {ex.Message}");
                }
            });

            return contacts.GroupBy(c => c.PhoneNumber)
                          .Select(g => g.First())
                          .OrderBy(c => c.DisplayName)
                          .ToList();
        }
#endif

        private List<Contact> GetMockContacts()
        {
            return new List<Contact>
            {
                new Contact("1", "John Doe", "0712345678") { IsValid = true },
                new Contact("2", "Jane Smith", "0787654321") { IsValid = true },
                new Contact("3", "Invalid User", "123456789") { IsValid = false }
            };
        }
    }
}
