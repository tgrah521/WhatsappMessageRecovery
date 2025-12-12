using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using WhatsappMessageRecovery.Model;
using WhatsappMessageRecovery.Services;
using WhatsappMessageRecovery.View;
using Contact = WhatsappMessageRecovery.Model.Contact;
#if ANDROID
using WhatsappMessageRecovery.Platforms.Android;
#endif

namespace WhatsappMessageRecovery.ViewModel
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<Contact> Contacts { get; set; } = new ObservableCollection<Contact>();

        public MainViewModel(MessageService messageService)
        {
#if ANDROID
            NotificationListener.OnMessageReceived += () =>
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    LoadMessages(messageService);
                });
            };
            LoadMessages(messageService);
#endif
        }


        public void LoadMessages(MessageService messageService)
        {
            try
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    Contacts.Clear();
                    var temp = new ObservableCollection<Contact>(messageService.LoadContacts());
                    Console.WriteLine("ContactSize: "+ Contacts.Count);
                    foreach (var c in temp)
                    {
                        if (c.Messages != null && c.Messages.Count > 0)
                        {
                            c.Messages = new ObservableCollection<Message>
                    {
                        c.Messages[^1]
                    };
                        }

                        Contacts.Add(c);
                    }
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine("Read error: " + ex.Message);
            }
        }


        public event PropertyChangedEventHandler PropertyChanged;
        void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    }
}
