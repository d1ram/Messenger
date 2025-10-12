using System;
using System.IO;
using System.Net.Http;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;

namespace naloga1;

public partial class MainWindow : Window
{
    private User You;
    private PrivateChat _openedChat;
    public MainWindow()
    {
        InitializeComponent();
        InitializeAppTest();
    }
    public void InitializeAppTest()
    {
        App.UserService.UserChanged += user => OnUserChanged(user);
        App.ChatService.ChatOpened += chat => OnChatOpened(chat);
        App.ChatService.ChatRemoved += chat => OnChatRemoved(chat);
        
        if (App.UserService.CurrentUser != null)
        {
            OnUserChanged(App.UserService.CurrentUser);
        }
        
        CreateTestUsers();
    }
    public void OnUserChanged(User user)
    {
        Dispatcher.UIThread.Post(() =>
        {
            You = user;
            AccountNameTextButton.Content = You.Nickname;
            var newImage = new Image();
            LoadAvatar(newImage, You.AvatarUrl, You.BorderColor);
            
            App.ChatService.ChatCreated += chat => OnChatCreated(chat);

            ButtonNewChat.IsVisible = true;
            
            AccountAvatarBorder.Child = newImage;
            // CreateTestChatsWithUser();
            ShowChats();
        });
    }
    public void OnChatCreated(PrivateChat chat)
    {
        Dispatcher.UIThread.Post(() =>
        {
            ShowChats();
        });
    }
    private void OnChatOpened(PrivateChat chat)
    {
        Dispatcher.UIThread.Post(() =>
        {
            OpenChat(chat);
        });
    }
    public void OnChatRemoved(PrivateChat chat)
    {
        Dispatcher.UIThread.Post(() =>
        {
            ShowChats();

            if (_openedChat?.ID == chat.ID)
            {
                CloseChat();
            }
        });
    }
    private void CloseChat()
    {
        _openListOfPrivateChats();
        _openedChat = null;
    }
    public void OpenRegistration()
    {
        var registrationWindow = new RegistrationWindow();
        registrationWindow.Show();
    }
    private void Registration_OnClick(object? sender, RoutedEventArgs e)
    {
        OpenRegistration();
    }
    public void CreateTestUsers() // TEST FUNCTION
    {
        App.UserService.CreateUser("Masturbek", new SolidColorBrush(Colors.Fuchsia), "https://st4.depositphotos.com/3584053/21809/i/1600/depositphotos_218097352-stock-photo-african-peoples-beauty-concept-macho.jpg");
        
        App.UserService.CreateUser("Igor", new SolidColorBrush(Colors.Firebrick), "https://cdn.weasyl.com/static/media/c8/c2/c7/c8c2c7ac23c2b0e546e75af3417d16f12f7af7cb2be79958f8791e27746ea788.png");
        
        App.UserService.CreateUser("Malika", new SolidColorBrush(Colors.Gold), "https://cdn.weasyl.com/static/media/c8/c2/c7/c8c2c7ac23c2b0e546e75af3417d16f12f7af7cb2be79958f8791e27746ea788.png");
        
        App.ChatService.CreatePrivateChat(App.UserService.GetUser("Masturbek"), App.UserService.GetUser("Igor")); // Timur <-> Igor
        App.ChatService.CreatePrivateChat(App.UserService.GetUser("Masturbek"), App.UserService.GetUser("Malika")); // Timur <-> Malika
        App.ChatService.CreatePrivateChat(App.UserService.GetUser("Malika"), App.UserService.GetUser("Igor")); // Malika <-> Igor
    }

    public void CreateTestChatsWithUser()
    {
        App.ChatService.CreatePrivateChat(App.UserService.GetUser("Masturbek")); // Me <-> Timur
        App.ChatService.CreatePrivateChat(App.UserService.GetUser("Igor")); // Me <-> Timur
        App.ChatService.CreatePrivateChat(App.UserService.GetUser("Malika")); // Me <-> Malika
    }
    public void ShowChats()
    {
        PrivateChatsStackPanel.Children.Clear();
        foreach (var chatKeyPair in App.ChatContainer.Chats)
        {
            if (You.CheckIfChatIsAssigned(chatKeyPair.Key))
            {
                var chat = chatKeyPair.Value;
                
                var chatBorder = new Border
                {
                    Margin = new Thickness(10),
                    BorderBrush = chat.GetCompanion(You).BorderColor,
                    BorderThickness = new Thickness(2),
                    Height = 50,
                    Name = chat.ToString(), 
                    Child = new TextBlock
                    {
                        VerticalAlignment = VerticalAlignment.Center,
                        Margin = new Thickness(10),
                        Text = "Chat with " + chat.GetCompanion(You).Nickname 
                    },
                };
            
                chatBorder.PointerPressed += (sender, e) => App.ChatService.OpenChat(chat.ID);
            
                PrivateChatsStackPanel.Children.Add(chatBorder);
            }
        }
    }
    private void OpenChat(PrivateChat chat)
    {
        CurrentStateTextBlock.Text = "Openning chat...";
        _openedChat = chat;
        PrivateChatsStackPanel.IsVisible = false;
        ChatGrid.IsVisible = true;

        foreach (var message in chat.Messages)
        {
            MessagesStackPanel.Children.Add(CreateMessageUI(message));
        }
        
        TopAvatarImage.Child = CreateAvatar(chat.GetCompanion(You), 30, 30);
        ChatWithTextBlock.Text = "Chat with " + chat.GetCompanion(You).Nickname;
        
        CurrentStateTextBlock.Text = "Chat Opened!";
    }
    private void OpenSettingsWindow_Click(object sender, RoutedEventArgs e)
    {
        var settingsWindow = new SettingsWindow();
        settingsWindow.Show();
    }
    private void OpenListOfPrivateChats(object? sender, PointerPressedEventArgs e)
    {
        _openListOfPrivateChats();
    }

    private void _openListOfPrivateChats()
    {
        PrivateChatsStackPanel.IsVisible = true;
        ChatGrid.IsVisible = false;

        MessagesStackPanel.Children.Clear();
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
                    var textMessage = new TextMessage(You, MessageInput.Text, 1);
                    MessagesStackPanel.Children.Add(CreateMessageUI(textMessage));
                    App.ChatService.SendTextMessage(_openedChat.ID, textMessage);
                    MessageInput.Clear();
                    break;
                case "SendCodeMessage":
                    var codeMessage = new CodeMessage(You, MessageInput.Text, "C#", 1); // <-- LANGUAGE заглушка пока что
                    MessagesStackPanel.Children.Add(CreateMessageUI(codeMessage));
                    App.ChatService.SendTextMessage(_openedChat.ID, codeMessage);
                    MessageInput.Clear();
                    break;
            }
        }
    }
    private void GetMessageTest(object? sender, RoutedEventArgs e)
    {
        var message = new TextMessage(_openedChat.GetCompanion(You), MessageInput.Text, 1);
        MessagesStackPanel.Children.Add(CreateMessageUI(message)); // <-- здесь будет логика получения сообщения
        App.ChatService.SendTextMessage(_openedChat.ID, message);
        MessageInput.Clear();
    }
    private StackPanel CreateMessageUI(Message message)
    {
        var messageContainer = new StackPanel 
        { 
            Orientation = Orientation.Horizontal,
            Margin = new Thickness(0, 5, 0, 0),
            HorizontalAlignment = (message.Sender.ID == You.ID ? HorizontalAlignment.Right : HorizontalAlignment.Left)
        };

        if (message.Sender.ID != You.ID)
        {
            messageContainer.Children.Add(CreateAvatar(message.Sender));
        }
        // Контент сообщения
        var content = message switch
        {
            TextMessage textMsg => CreateTextMessageContent(textMsg),
            CodeMessage codeMsg => CreateCodeMessageContent(codeMsg)
        };

        messageContainer.Children.Add(content);
        
        if (message.Sender.ID == You.ID)
        {
            messageContainer.Children.Add(CreateAvatar(message.Sender));
        }
        return messageContainer;
    }
    private Border CreateAvatar(User user, int width = 40, int height = 40)
    {
        var avatarImage = new Image();
        LoadAvatar(avatarImage, user.AvatarUrl, user.BorderColor);

        return new Border
        {
            Width = width,
            Height = height,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(5, 0, 5, 0),
            CornerRadius = new CornerRadius(20),
            ClipToBounds = true,
            Child = avatarImage
        };
    }
    private Border CreateTextMessageContent(TextMessage message)
    {
        return new Border
        {
            HorizontalAlignment = (message.Sender.ID == You.ID ? HorizontalAlignment.Right : HorizontalAlignment.Left) ,
            Background = new SolidColorBrush(Colors.White),
            BorderBrush = message.Sender.BorderColor,
            BorderThickness = new Thickness(2),
            CornerRadius = new CornerRadius(10),
            Padding = new Thickness(5),
            Margin = new Thickness(0,5,0,0),
            MaxWidth = 400,

            Child = new StackPanel
            {
                Children =
                {
                    new TextBlock 
                    { 
                        Text = $"{message.Sender.Nickname}",
                        FontWeight = FontWeight.Bold,
                        Foreground = message.Sender.BorderColor,
                        HorizontalAlignment = (message.Sender.ID == You.ID ? HorizontalAlignment.Right : HorizontalAlignment.Left)
                    },
                    new TextBlock
                    {
                        Text = message.Text,
                        TextWrapping = TextWrapping.Wrap,
                        Margin = new Thickness(0, 2, 0, 0)
                    },
                    new TextBlock
                    {
                        Text = message.Time.ToString("HH:mm"),
                        FontSize = 10,
                        Foreground = new SolidColorBrush(Colors.Gray),
                        HorizontalAlignment = HorizontalAlignment.Right,
                        Margin = new Thickness(0, 5, 0, 0)
                    }
                }
            }
        };
    }
    private Border CreateCodeMessageContent(CodeMessage message)
    {
        return new Border
        {
            HorizontalAlignment = (message.Sender.ID == You.ID ? HorizontalAlignment.Right : HorizontalAlignment.Left) ,
            Background = new SolidColorBrush(Colors.LightGray),
            BorderBrush = message.Sender.BorderColor,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(5),
            Padding = new Thickness(5),
            Margin = new Thickness(0,5,0,0),
            MaxWidth = 400,

            Child = new StackPanel
            {
                Children =
                {
                    new TextBlock 
                    { 
                        Text = $"📝 {message.Language.ToUpper()} • {message.Sender.Nickname}",
                        FontWeight = FontWeight.Bold,
                        FontSize = 12,
                        Foreground = message.Sender.BorderColor
                    },
                    new Border
                    {
                        Background = new SolidColorBrush(Colors.White),
                        BorderThickness = new Thickness(1),
                        BorderBrush = new SolidColorBrush(Colors.LightGray),
                        Padding = new Thickness(8),
                        Margin = new Thickness(0, 5, 0, 0),
                        Child = new TextBlock
                        {
                            Text = message.CodeText,
                            FontFamily = new FontFamily("Consolas"),
                            FontSize = 12,
                            TextWrapping = TextWrapping.Wrap
                        }
                    },
                    new TextBlock
                    {
                        Text = message.Time.ToString("HH:mm"),
                        FontSize = 10,
                        Foreground = new SolidColorBrush(Colors.Gray),
                        HorizontalAlignment = HorizontalAlignment.Right,
                        Margin = new Thickness(0, 5, 0, 0)
                    }
                }
            }
        };
    }
    private async void LoadAvatar(Image avatar,string RequestURL, SolidColorBrush placeholderColor = null)
    {
        try
        {
            using var client = new HttpClient();
            var bytes = await client.GetByteArrayAsync(RequestURL);
            using var stream = new MemoryStream(bytes);
            avatar.Source = new Bitmap(stream);
        }
        catch (Exception ex)
        {
            // Запасной вариант - цветной прямоугольник
            avatar.Source = CreatePlaceholderImage(40, 40, (placeholderColor == null ? Colors.DodgerBlue : placeholderColor.Color));
        }
    }
    private Bitmap CreatePlaceholderImage(int width, int height, Color color)
    {
        var writeableBitmap = new WriteableBitmap(
            new PixelSize(width, height), 
            new Vector(96, 96), 
            PixelFormat.Bgra8888);
    
        using (var lockContext = writeableBitmap.Lock())
        {
            // Создаем массив пикселей
            var pixels = new byte[width * height * 4];
        
            // Заполняем массив цветом
            for (int i = 0; i < pixels.Length; i += 4)
            {
                pixels[i] = color.B;     // Blue
                pixels[i + 1] = color.G; // Green
                pixels[i + 2] = color.R; // Red
                pixels[i + 3] = color.A; // Alpha
            }
        
            // Копируем массив в bitmap
            System.Runtime.InteropServices.Marshal.Copy(
                pixels, 0, lockContext.Address, pixels.Length);
        }
    
        return writeableBitmap;
    }
}

