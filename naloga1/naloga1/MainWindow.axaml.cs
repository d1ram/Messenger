using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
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
        _viewModel.Login("Malika");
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
        PrivateChatsStackPanel.Children.Clear();
        var listOfChats = _viewModel.ShowChats();
        
        foreach (var chatBorder in listOfChats)
        {
            chatBorder.PointerPressed += (sender, e) => 
            {
                if (sender is Border border && border.Tag is int chatId)
                {
                    OpenChat(chatId);
                }
            };
            PrivateChatsStackPanel.Children.Add(chatBorder);
        }
    }

    private void OpenChatUi()
    {
        PrivateChatsStackPanel.IsVisible = false;
        ChatGrid.IsVisible = true;
    }
    
    private void OpenChat(int chatId)
    {
        OpenChatUi();
        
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
        PrivateChatsStackPanel.IsVisible = true;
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

    private void ButtonNewChat_OnClick(object? sender, RoutedEventArgs e)
    {
        _viewModel.OpenChatCreationWindow();
    }

    private void Button_OnClick(object? sender, RoutedEventArgs e)
    {
        _viewModel.TestDeleteUser();
        ShowChats();
    }
}

