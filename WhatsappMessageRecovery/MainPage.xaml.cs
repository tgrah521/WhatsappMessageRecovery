using Newtonsoft.Json;
using System.Collections.ObjectModel;
using System.ComponentModel;
using WhatsappMessageRecovery.Model;
#if ANDROID
using WhatsappMessageRecovery.Platforms.Android;
#endif
using Contact = WhatsappMessageRecovery.Model.Contact;
using WhatsappMessageRecovery.ViewModel;
using WhatsappMessageRecovery.View;
using System.Windows.Input;
using WhatsappMessageRecovery.Services;


namespace WhatsappMessageRecovery
{
    public partial class MainPage : ContentPage
    {
        public MainViewModel ViewModel { get; set; }

        public MessageService MessageService = new MessageService();


        public MainPage()
        {
            InitializeComponent();
            ViewModel = new MainViewModel(MessageService);
            BindingContext = ViewModel;
            Console.WriteLine("INTIALIZE");
        }

        private async void ContactsView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is Contact selected)
            {
                var chatPage = new ChatPage();
                var vm = chatPage.BindingContext as ChatViewModel;

                vm.Initialize(selected.From, MessageService);

                await Navigation.PushAsync(chatPage);

                ((CollectionView)sender).SelectedItem = null;
            }
        }

    }
}

