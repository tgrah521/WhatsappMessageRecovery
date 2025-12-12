using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Contact = WhatsappMessageRecovery.Model.Contact;

namespace WhatsappMessageRecovery.Services
{
    public class MessageService
    {
        public List<Contact> Contacts {  get; set; }

        public MessageService() {
            Contacts = LoadContacts();
        }

        public List<Contact> LoadContacts()
        {
            string folder = System.IO.Path.Combine(FileSystem.AppDataDirectory, "data");
            string filePath = System.IO.Path.Combine(folder, "messages.json");

            if (!System.IO.File.Exists(filePath))
                return new List<Contact>();

            string jsonData = System.IO.File.ReadAllText(filePath);
            return JsonConvert.DeserializeObject<List<Contact>>(jsonData) ?? new List<Contact>();
        }

        public Contact GetContact(string From)
        {
            return Contacts.Find(x => x.From == From);
        } 
    }
}
