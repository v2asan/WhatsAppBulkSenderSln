// ViewModels/MainViewModel.cs
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using WhatsAppBulkSender.Mobile.Models;
using WhatsAppBulkSender.Mobile.Services;
using WhatsAppBulkSender.Mobile.Services.Interfaces;
using Contact = WhatsAppBulkSender.Mobile.Models.Contact;

namespace WhatsAppBulkSender.Mobile.ViewModels
{
    public partial class MainViewModel : BaseViewModel
    {
        private readonly IContactService _contactService;
        private readonly IExcelService _excelService;
        private readonly SettingsService _settingsService;

        [ObservableProperty]
        ObservableCollection<Contact> validContacts = new();

        [ObservableProperty]
        ObservableCollection<Contact> invalidContacts = new();

        [ObservableProperty]
        ObservableCollection<Contact> filteredValidContacts = new();

        [ObservableProperty]
        string searchText = string.Empty;

        [ObservableProperty]
        bool isAllValidSelected = false;

        [ObservableProperty]
        int selectedValidCount = 0;

        [ObservableProperty]
        int totalValidCount = 0;

        [ObservableProperty]
        int totalInvalidCount = 0;

        [ObservableProperty]
        bool hasContacts = false;

        public MainViewModel(IContactService contactService, IExcelService excelService, SettingsService settingsService)
        {
            _contactService = contactService;
            _excelService = excelService;
            _settingsService = settingsService;
            Title = "WhatsApp Bulk Sender";
        }

        partial void OnSearchTextChanged(string value)
        {
            FilterValidContacts();
        }

        partial void OnIsAllValidSelectedChanged(bool value)
        {
            foreach (var contact in FilteredValidContacts)
            {
                contact.IsSelected = value;
            }
            UpdateSelectedCount();
        }

        [RelayCommand]
        public async Task LoadContacts()
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;

                var contacts = await _contactService.GetContactsAsync();

                ValidContacts.Clear();
                InvalidContacts.Clear();

                foreach (var contact in contacts)
                {
                    // Subscribe to selection changes
                    contact.PropertyChanged += (s, e) =>
                    {
                        if (e.PropertyName == nameof(Contact.IsSelected))
                        {
                            UpdateSelectedCount();
                        }
                    };

                    if (contact.IsValid)
                    {
                        ValidContacts.Add(contact);
                    }
                    else
                    {
                        InvalidContacts.Add(contact);
                    }
                }

                UpdateCounts();
                FilterValidContacts();
                HasContacts = contacts.Any();
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"Error loading contacts: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        public async Task MoveToInvalid(Contact contact)
        {
            if (contact == null) return;

            contact.IsSelected = false;
            contact.IsValid = false;

            ValidContacts.Remove(contact);
            InvalidContacts.Add(contact);

            UpdateCounts();
            FilterValidContacts();
        }

        [RelayCommand]
        public async Task MoveSelectedToInvalid()
        {
            var selectedContacts = ValidContacts.Where(c => c.IsSelected).ToList();

            foreach (var contact in selectedContacts)
            {
                contact.IsSelected = false;
                contact.IsValid = false;
                ValidContacts.Remove(contact);
                InvalidContacts.Add(contact);
            }

            UpdateCounts();
            FilterValidContacts();
        }

        [RelayCommand]
        public async Task FixInvalidNumber(Contact contact)
        {
            if (contact == null) return;

            string result = await Shell.Current.DisplayPromptAsync(
                "Fix Number",
                $"Current: {contact.OriginalPhoneNumber}\nEnter corrected number:",
                "Validate",
                "Cancel",
                placeholder: contact.OriginalPhoneNumber);

            if (!string.IsNullOrEmpty(result))
            {
                var cleanedNumber = PhoneNumberValidator.CleanPhoneNumber(result);

                if (PhoneNumberValidator.IsValidSriLankanNumber(cleanedNumber))
                {
                    contact.PhoneNumber = PhoneNumberValidator.FormatSriLankanNumber(cleanedNumber);
                    contact.IsValid = true;
                    contact.IsSelected = false;

                    InvalidContacts.Remove(contact);
                    ValidContacts.Add(contact);

                    // Subscribe to selection changes for the moved contact
                    contact.PropertyChanged += (s, e) =>
                    {
                        if (e.PropertyName == nameof(Contact.IsSelected))
                        {
                            UpdateSelectedCount();
                        }
                    };

                    UpdateCounts();
                    FilterValidContacts();

                    await Shell.Current.DisplayAlert("Success", "Number fixed and moved to valid list!", "OK");
                }
                else
                {
                    await Shell.Current.DisplayAlert("Invalid", "The entered number is still not a valid Sri Lankan mobile number.", "OK");
                }
            }
        }

        [RelayCommand]
        public async Task AddNewNumber()
        {
            var contactName = await Shell.Current.DisplayPromptAsync(
                "Add Contact",
                "Enter contact name:",
                "Next",
                "Cancel");

            if (string.IsNullOrEmpty(contactName)) return;

            var phoneNumber = await Shell.Current.DisplayPromptAsync(
                "Add Contact",
                "Enter mobile number:",
                "Add",
                "Cancel");

            if (string.IsNullOrEmpty(phoneNumber)) return;

            var cleanedNumber = PhoneNumberValidator.CleanPhoneNumber(phoneNumber);

            // Check for duplicates
            var existingContact = ValidContacts.FirstOrDefault(c => c.PhoneNumber == cleanedNumber) ??
                                InvalidContacts.FirstOrDefault(c => c.PhoneNumber == cleanedNumber);

            if (existingContact != null)
            {
                await Shell.Current.DisplayAlert("Duplicate", "This number already exists in your contacts.", "OK");
                return;
            }

            if (PhoneNumberValidator.IsValidSriLankanNumber(cleanedNumber))
            {
                var formattedNumber = PhoneNumberValidator.FormatSriLankanNumber(cleanedNumber);
                var newContact = new Contact(Guid.NewGuid().ToString(), contactName, formattedNumber)
                {
                    OriginalPhoneNumber = phoneNumber,
                    IsValid = true
                };

                // Subscribe to selection changes
                newContact.PropertyChanged += (s, e) =>
                {
                    if (e.PropertyName == nameof(Contact.IsSelected))
                    {
                        UpdateSelectedCount();
                    }
                };

                ValidContacts.Add(newContact);
                UpdateCounts();
                FilterValidContacts();

                await Shell.Current.DisplayAlert("Success", $"Contact '{contactName}' added successfully!", "OK");
            }
            else
            {
                var newContact = new Contact(Guid.NewGuid().ToString(), contactName, cleanedNumber)
                {
                    OriginalPhoneNumber = phoneNumber,
                    IsValid = false
                };

                InvalidContacts.Add(newContact);
                UpdateCounts();

                await Shell.Current.DisplayAlert("Invalid Number", $"Contact '{contactName}' added to invalid list. Please fix the number.", "OK");
            }
        }

        [RelayCommand]
        public async Task SendMessage()
        {
            var selectedContacts = ValidContacts.Where(c => c.IsSelected).ToList();

            if (!selectedContacts.Any())
            {
                await Shell.Current.DisplayAlert("No Selection", "Please select at least one contact.", "OK");
                return;
            }

            var phoneNumbers = selectedContacts.Select(c => c.PhoneNumber).ToList();

            await Shell.Current.GoToAsync($"sendmessage?count={selectedContacts.Count}");
        }

        [RelayCommand]
        public async Task ExportToExcel()
        {
            if (!HasContacts)
            {
                await Shell.Current.DisplayAlert("No Data", "No contacts available to export.", "OK");
                return;
            }

            try
            {
                IsBusy = true;

                var filePath = await _excelService.ExportContactsToExcelAsync(
                    ValidContacts.ToList(),
                    InvalidContacts.ToList());

                await Shell.Current.DisplayAlert("Export Complete",
                    $"Excel file exported successfully!\n\nValid: {TotalValidCount}\nInvalid: {TotalInvalidCount}\n\nFile saved to: {Path.GetFileName(filePath)}",
                    "OK");
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Export Error", $"Error exporting file: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        public async Task OpenSettings()
        {
            await Shell.Current.GoToAsync("settings");
        }

        private void FilterValidContacts()
        {
            FilteredValidContacts.Clear();
            var filtered = string.IsNullOrEmpty(SearchText) ?
    ValidContacts.ToList() :
    ValidContacts.Where(c =>
        c.DisplayName.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
        c.PhoneNumber.Contains(SearchText)).ToList();
            /*var filtered = string.IsNullOrEmpty(SearchText) ?
                ValidContacts :
                ValidContacts.Where(c =>
                    c.DisplayName.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    c.PhoneNumber.Contains(SearchText)).ToList();*/

            foreach (var contact in filtered)
            {
                FilteredValidContacts.Add(contact);
            }
        }

        private void UpdateSelectedCount()
        {
            SelectedValidCount = ValidContacts.Count(c => c.IsSelected);
        }

        private void UpdateCounts()
        {
            TotalValidCount = ValidContacts.Count;
            TotalInvalidCount = InvalidContacts.Count;
            UpdateSelectedCount();
        }

        public List<string> GetSelectedPhoneNumbers()
        {
            return ValidContacts.Where(c => c.IsSelected).Select(c => c.PhoneNumber).ToList();
        }
    }
}