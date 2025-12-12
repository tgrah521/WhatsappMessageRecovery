using WhatsappMessageRecovery.ViewModel;
using System.Collections;

namespace WhatsappMessageRecovery.View;

public partial class ChatPage : ContentPage
{

    public ChatViewModel ViewModel { get; set; }

    public ChatPage()
    {
        InitializeComponent();
        ViewModel = new ChatViewModel();
        BindingContext = ViewModel;

        ViewModel.ScrollToEndRequested += OnScrollToEndRequested;

    }


    private async void OnScrollToEndRequested()
    {
        await Task.Delay(50);

        if (MessagesView.ItemsSource is IList list && list.Count > 0)
        {
            MessagesView.ScrollTo(list.Count - 1, position: ScrollToPosition.End, animate: false);
        }
    }

}