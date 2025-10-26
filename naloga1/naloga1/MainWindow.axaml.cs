using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using naloga1.ViewModels;

namespace naloga1;

public partial class MainWindow : Window
{
    private MainWindowViewModel _viewModel;
    private string _currentUserName;
    public string CurrentUserName
    {
        get => _currentUserName;
        set => _currentUserName = value;
    }
    public MainWindow(MainWindowViewModel mainWindowViewModel)
    {
        InitializeComponent();
        _openListOfPrivateChats();
        _viewModel = mainWindowViewModel;
        _viewModel.ChatsChanged += () => ShowChats();
        _viewModel.LoginToAccount += () => UserLogin();
        _viewModel.ChatDeleted += () => CloseChat();
    }
    private void Registration_OnClick(object? sender, RoutedEventArgs e)
    {
        _viewModel.OpenRegistration();
    }

    private void UserLogin()
    {
        ButtonNewChat.IsVisible = true;
        AccountNameTextButton.Content = _viewModel.CurrentUser.Nickname;
        _currentUserName = _viewModel.CurrentUser.Nickname;
        AccountAvatarBorder.Child = _viewModel.UserAvatar;
        
        _openListOfPrivateChats();
    }
    public void ShowChats()
    {
        App_Content_LeftDockPanel_Chats.Items.Clear();
        var listOfChats = _viewModel.ShowChats();
        
        foreach (var chatBorder in listOfChats)
        {
            App_Content_LeftDockPanel_Chats.Items.Add(chatBorder);
        }
        
        App_Content_LeftDockPanel_Chats.SelectionChanged += (sender, e) => 
        {
            if (App_Content_LeftDockPanel_Chats.SelectedItem is Border border && border.Tag is int chatId)
            {
                OpenChat(chatId);
            }
        };
    }

    private void OpenChatUi()
    {
        ChatPlaceHolder.IsVisible = false;
        ChatGrid.IsVisible = true;
    }
    
    private void OpenChat(int chatId)
    {
        OpenChatUi();
        
        MessagesStackPanel.Children.Clear();
        // Получаем сообщения из ViewModel
        var messages = _viewModel.OpenChat(chatId);
        foreach (var messagePanel in messages)
        {
            MessagesStackPanel.Children.Add(messagePanel);
        }
        
        // Устанавливаем аватар и никнейм из ViewModel
        TopAvatarImage.Child = _viewModel.CompanionAvatar;
        ChatWithTextBlock.Text = _viewModel.CompanionNickname;
    }
    private void CloseChat()
    {
        _openListOfPrivateChats();
        _viewModel.CloseChat(); // <- viewmodel, void (openedChat = null)
    }
    private void _openListOfPrivateChats()
    {
        ChatPlaceHolder.IsVisible = true;
        ChatGrid.IsVisible = false;

        MessagesStackPanel.Children.Clear();
    }
    private void OpenListOfPrivateChats(object? sender, PointerPressedEventArgs e)
    {
        _openListOfPrivateChats();
    }
    private void ToggleButton_Click(object? sender, RoutedEventArgs e)
    {
        LeftDockPanel.IsVisible = !LeftDockPanel.IsVisible;
        ToggleButton.Content = (LeftDockPanel.IsVisible ? "-" : "+");
    }

    private void SendMessage(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button)
        {
            var action = button.Tag as string;

            switch (action)
            {
                case "SendTextMessage":
                    var textMessageBorder = _viewModel.SendMessage("SendTextMessage", MessageInput.Text); // <- viewmodel, should return border
                    MessagesStackPanel.Children.Add(textMessageBorder);
                    MessageInput.Clear();
                    break;
                case "SendCodeMessage":
                    var codeMessageBorder = _viewModel.SendMessage("SendCodeMessage", MessageInput.Text, "C#"); // <-viewmodel, should return border
                    MessagesStackPanel.Children.Add(codeMessageBorder);
                    MessageInput.Clear();
                    break;
            }
        }
    }
    private void GetMessageTest(object? sender, RoutedEventArgs e)
    {
        var messageBorder = _viewModel.GetMessageTest(MessageInput.Text); // <- viewmodel, should return border
        MessagesStackPanel.Children.Add(messageBorder);
        MessageInput.Clear();
    }
    private void MenuItem_OnClick(object? sender, RoutedEventArgs e)
    {
        Close();
    }

    private void App_Content_LeftDockPanel_Chats_OnDoubleTapped(object? sender, TappedEventArgs e) { }
    
    private async Task ShowSimpleMessage(string message, string title = "Obvestilo")
    {
        var dialog = new Window
        {
            Title = title,
            Width = 400,
            Height = 180,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            CanResize = false
        };

        var stackPanel = new StackPanel
        {
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Spacing = 20
        };

        stackPanel.Children.Add(new TextBlock 
        { 
            Text = message, 
            TextWrapping = TextWrapping.Wrap,
            TextAlignment = TextAlignment.Center,
            Margin = new Thickness(20)
        });

        var button = new Button { Content = "V redu", Width = 80 };
        button.Click += (s, e) => dialog.Close();
        stackPanel.Children.Add(button);
    
        dialog.Content = stackPanel;
        await dialog.ShowDialog(this);
    }

    private async void AddStatic(object? sender, RoutedEventArgs e)
    {
        _viewModel.CreateTestUsers();
        await ShowSimpleMessage(
            "Added static users: \n• Masturbek\n• Igor\n• Malika",
            "DodajStaticni");
    }
    private async void EditStatic(object? sender, RoutedEventArgs e)
    {
        await ShowSimpleMessage(
            "Edited chats with:\n• Masturbek\n• Igor\n• Malika",
            "Uredi statično"
        );
    }

    private async void AddDynamic(object? sender, RoutedEventArgs e)
    {
        _viewModel.RegisterUser("Ivan", "https://media.tenor.com/QKK1um2qExcAAAAe/funny-tongue.png");
        await ShowSimpleMessage(
            "Added new user Ivan.",
            "Dodaj Dynamic");
    }

    private void ChatCreation_OnClick(object? sender, RoutedEventArgs e)
    {
        _viewModel.OpenChatCreationWindow();
    }
    private async void EditDynamic(object? sender, RoutedEventArgs e)
    {
        _viewModel.EditChat("Igor");
        await ShowSimpleMessage(
            "Chat with Igor cleared.",
            "Uredi");
    }
    private async void DeleteDynamic(object? sender, RoutedEventArgs e)
    {
        _viewModel.TestDeleteUser();
        await ShowSimpleMessage(
            "User Igor and all of his chats deleted.",
            "Uredi");
        ShowChats();
    }
}

