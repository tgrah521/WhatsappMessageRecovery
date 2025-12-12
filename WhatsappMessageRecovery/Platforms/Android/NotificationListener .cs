#if ANDROID
using Android.App;
using Android.OS;
using Android.Service.Notification;
using Newtonsoft.Json;
using System.Collections.ObjectModel;
using System.Linq;
using WhatsappMessageRecovery.Model;
using static Java.Util.Jar.Attributes;
using Contact = WhatsappMessageRecovery.Model.Contact;
using Message = WhatsappMessageRecovery.Model.Message;
#endif

namespace WhatsappMessageRecovery.Platforms.Android
{
    [Service(
        Name = "com.whatsappmessagerecovery.notificationlistener",
        Permission = "android.permission.BIND_NOTIFICATION_LISTENER_SERVICE",
        Exported = true)]
    [IntentFilter(new[] { "android.service.notification.NotificationListenerService" })]
    public class NotificationListener : NotificationListenerService
    {
        public static Action? OnMessageReceived;

        private List<Message> _lastReceivedMessages = new List<Message>();

        public override void OnNotificationPosted(StatusBarNotification sbn)
        {
#if ANDROID
            var package = sbn.PackageName;
            if (!package.Equals("com.whatsapp", System.StringComparison.OrdinalIgnoreCase))
                return;

            var extras = sbn.Notification.Extras;
            long ts = sbn.Notification.When;
            long postTs = sbn.PostTime;
            string contactName = extras.GetCharSequence("android.title")?.ToString();
            if (string.IsNullOrWhiteSpace(contactName) || ExcludeContact(contactName))
                return;

            void ValidCheck(string from, string text)
            {
                if (string.IsNullOrWhiteSpace(text))
                    return;

                if (text.IndexOf("neue Nachrichten", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || text.IndexOf("new messages", System.StringComparison.OrdinalIgnoreCase) >= 0)
                    return;
                if (DuplicateCheck(text))
                    return;

                SaveMessage(from, text);
            }

            try
            {
                var parcelables = extras.GetParcelableArray("android.messages");
                if (parcelables != null && parcelables.Length > 0)
                {
                    foreach (var p in parcelables)
                    {
                        if (p is Bundle bundle)
                        {
                            string text = bundle.GetCharSequence("text")?.ToString()
                                          ?? bundle.GetCharSequence("android.text")?.ToString();
                            string sender = bundle.GetCharSequence("sender")?.ToString()
                                            ?? bundle.GetCharSequence("android.title")?.ToString();

                            ValidCheck(sender ?? contactName, text);
                        }
                        else
                        {
                            ValidCheck(contactName, p?.ToString());
                        }
                    }
                    return;
                }
                string textFallback = extras.GetCharSequence("android.text")?.ToString();
                ValidCheck(contactName, textFallback);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Fehler beim Parsen von Notification: " + ex.Message);
            }
#endif
        }

        private void SaveMessage(string from, string text)
        {
            string folder = System.IO.Path.Combine(this.FilesDir.AbsolutePath, "data");
            if (!System.IO.Directory.Exists(folder))
                System.IO.Directory.CreateDirectory(folder);

            string filePath = System.IO.Path.Combine(folder, "messages.json");
            var contacts = new System.Collections.Generic.List<Contact>();
            if (System.IO.File.Exists(filePath))
            {
                try
                {
                    string jsonData = System.IO.File.ReadAllText(filePath);
                    contacts = JsonConvert.DeserializeObject<System.Collections.Generic.List<Contact>>(jsonData)
                               ?? new System.Collections.Generic.List<Contact>();
                }
                catch
                {
                    contacts = new System.Collections.Generic.List<Contact>();
                }
            }

            var existing = contacts.Find(c => c.From.Equals(from, System.StringComparison.OrdinalIgnoreCase));

            var newMessage = new Message(text, System.DateTime.Now);

            if (existing != null)
            {

                    existing.Messages.Add(newMessage);
            }
            else
            {
                var newContact = new Contact(from, new ObservableCollection<Message> { newMessage });
                contacts.Add(newContact);
            }

            AddLastReceivedMessage(newMessage);
            string output = JsonConvert.SerializeObject(contacts, Formatting.Indented);
            System.IO.File.WriteAllText(filePath, output);

            OnMessageReceived?.Invoke();
        }

        private bool ExcludeContact(string contact)
        {
            return (contact == "Whatsapp" || contact == "Backup wird erstellt" || contact == "Backup konnte nicht abgeschlossen werden") ;
        }

        private bool DuplicateCheck(string text)
        {
            return _lastReceivedMessages.Any(m => m.Text.Equals(text, StringComparison.OrdinalIgnoreCase));
        }

        private void AddLastReceivedMessage(Message message)
        {
            if (_lastReceivedMessages.Count == 10)
            {
                _lastReceivedMessages.RemoveAt(0); 
            }

            _lastReceivedMessages.Add(message);
        }


    }
}
