using System.Collections.ObjectModel;
using System.Windows.Input;
using WhatsappMessageRecovery.Model;
using WhatsappMessageRecovery.Services;
using Contact = WhatsappMessageRecovery.Model.Contact;

namespace WhatsappMessageRecovery.ViewModel
{
    public class ChatViewModel : BaseViewModel
    {
        public ObservableCollection<Message> Messages { get; set; } = new ObservableCollection<Message>();

        public event Action ScrollToEndRequested;

        public void Initialize(string from, MessageService messageService)
        {
            Contact contact = messageService.GetContact(from);
            if (contact != null)
            {
                Messages.Clear();
                foreach (var msg in contact.Messages)
                {
                    Messages.Add(msg);
                }
            }
            ScrollToEndRequested?.Invoke();
            Console.WriteLine($"Called!: {Messages.Count}");
        }


    }
}
