using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using naloga1.ViewModels;
using Tmds.DBus.Protocol;

namespace naloga1;

public partial class MainWindow : Window
{
    private MainWindowViewModel _viewModel;
    public MainWindow(MainWindowViewModel mainWindowViewModel)
    {
        InitializeComponent();
        _viewModel = mainWindowViewModel;
        DataContext = _viewModel;
        _viewModel.ChatsChanged += () => ShowChats();
        _viewModel.ChatDeleted += () => CloseChat();
    }
    private void Registration_OnClick(object? sender, RoutedEventArgs e)
    {
        _viewModel.OpenRegistration();
    }
    public void ShowChats()
    {
        _viewModel.ShowChats();
        
        App_Content_LeftDockPanel_Chats.SelectionChanged += (sender, e) => 
        {
            if (App_Content_LeftDockPanel_Chats.SelectedItem is Border border && border.Tag is int chatId)
            {
                OpenChat(chatId);
            }
        };
    }
    
    private void OpenChat(int chatId)
    {
        _viewModel.OpenChat(chatId); 
    }
    private void CloseChat() 
    {
        _viewModel.CloseChat();
    }
    private void SendMessage(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button)
        {
            var action = button.Tag as string;
            
            _viewModel.SendMessage(action, "C#"); 
        }
    }
    private void GetMessageTest(object? sender, RoutedEventArgs e)
    {
        _viewModel.GetMessageTest();
    }
    private void MenuItem_OnClick(object? sender, RoutedEventArgs e)
    {
        Close();
    }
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
    private void EditDynamic(object? sender, RoutedEventArgs e)
    {
        if (App_Content_LeftDockPanel_Chats.SelectedItem is Border border && border.Tag is int chatId)
        {
            _viewModel.OpenEditChatWindow(chatId);
        }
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

