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
    public class MainViewModel : BaseViewModel, INotifyPropertyChanged
    {
        public ObservableCollection<Contact> Contacts { get; set; } = new ObservableCollection<Contact>();

        private MessageService messageService;

        public MainViewModel(MessageService _messageService)
        {
            this.messageService = _messageService;

#if ANDROID
            NotificationListener.OnMessageReceived += () =>
            {
                            MainThread.BeginInvokeOnMainThread(() =>
                {
                    RefreshContactList();
                });
                
            };


            messageService.RefreshContacts += RefreshContactList;

            RefreshContactList();

#endif
        }

        private void RefreshContactList()
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                Contacts.Clear();

                foreach (var c in messageService.LoadContacts())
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



        public event PropertyChangedEventHandler PropertyChanged;
        void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    }
}
