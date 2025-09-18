using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Contact = WhatsAppBulkSender.Mobile.Models.Contact;
namespace WhatsAppBulkSender.Mobile.Services.Interfaces
{
    public interface IContactService
    {
        Task<List<Contact>> GetContactsAsync();
        Task<bool> RequestContactPermissionAsync();
    }
}
