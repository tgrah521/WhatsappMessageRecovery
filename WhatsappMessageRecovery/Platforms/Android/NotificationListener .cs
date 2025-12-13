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

        public override void OnNotificationPosted(StatusBarNotification sbn)
        {
#if ANDROID
            var package = sbn.PackageName;
            bool isSaved = false;
            Console.WriteLine("Message received");
            if (!package.Equals("com.whatsapp", System.StringComparison.OrdinalIgnoreCase))
                return;

            var extras = sbn.Notification.Extras;
            long ts = sbn.Notification.When;
            long postTs = sbn.PostTime;
            string contactName = extras.GetCharSequence("android.title")?.ToString();
            Console.WriteLine($"{contactName}");
            if (string.IsNullOrWhiteSpace(contactName) || ExcludeContact(contactName))
                return;

            void ValidCheck(string from, string text)
            {
                if (string.IsNullOrWhiteSpace(text))
                    return;

                if (text.IndexOf("neue Nachrichten", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || text.IndexOf("new messages", System.StringComparison.OrdinalIgnoreCase) >= 0)
                    return;
                Console.WriteLine($"{from} {text}");
                SaveMessage(from, text);
            }

            try
            {
                var parcelables = extras.GetParcelableArray("android.messages");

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

            string output = JsonConvert.SerializeObject(contacts, Formatting.Indented);
            System.IO.File.WriteAllText(filePath, output);

            OnMessageReceived?.Invoke();
        }

        private bool ExcludeContact(string contact)
        {
            return (contact == "Whatsapp" || contact == "Backup wird erstellt" || contact == "Backup konnte nicht abgeschlossen werden") ;
        }


    }
}
