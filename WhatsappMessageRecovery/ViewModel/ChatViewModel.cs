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

        public ICommand DeleteContactCommand { get; }
        private Contact _contact;

        private MessageService messageService;

        public ChatViewModel()
        {
            DeleteContactCommand = new Command(DeleteContact);
        }

        public void Initialize(string from, MessageService _messageService)
        {
            messageService = _messageService;
            _contact = _messageService.GetContact(from);
            if (_contact != null)
            {
                Messages.Clear();
                foreach (var msg in _contact.Messages)
                {
                    Messages.Add(msg);
                }
            }
            ScrollToEndRequested?.Invoke();
            Console.WriteLine($"Called!: {Messages.Count}");
        }

        private async void DeleteContact()
        {
            if (_contact == null)
                return;

            bool confirm = await Shell.Current.DisplayAlert(
                "Kontakt löschen",
                $"Willst du die Unterhaltung mit {_contact.From} wirklich löschen?",
                "Ja",
                "Abbrechen");

            if (!confirm)
                return;
            messageService.DeleteContact(_contact);

            await Shell.Current.GoToAsync("..");
        }


    }
}
