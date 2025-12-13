using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Contact = WhatsappMessageRecovery.Model.Contact;

namespace WhatsappMessageRecovery.Services
{
    public class MessageService
    {
        public List<Contact> Contacts {  get; set; }

        public event Action RefreshContacts;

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
            Contacts = JsonConvert.DeserializeObject<List<Contact>>(jsonData) ?? new List<Contact>();
            return Contacts;
        }

        public Contact GetContact(string From)
        {
            Contacts = LoadContacts();
            return Contacts.Find(x => x.From == From);
        }

        public void DeleteContact(Contact contact)
        {
            if (contact == null)
                return;

            Contacts.RemoveAll(c => c.From == contact.From);
            SaveList();
            RefreshContacts?.Invoke();
        }

        private void SaveList()
        {
            string folder = System.IO.Path.Combine(FileSystem.AppDataDirectory, "data");
            string filePath = System.IO.Path.Combine(folder, "messages.json");
            string output = JsonConvert.SerializeObject(Contacts, Formatting.Indented);
            System.IO.File.WriteAllText(filePath, output);
        }
    }
}
