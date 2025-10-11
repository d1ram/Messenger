using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Net.Http;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data.Converters;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using static naloga1.User;
using static naloga1.Message;


namespace naloga1;

public partial class MainWindow : Window
{
    private User You;
    public static ObservableDictionary<int, PrivateChat> listOfChats;
    public static int ChatID;
    private KeyValuePair<int, PrivateChat> OpenedChat;
    
    public MainWindow()
    {
        InitializeComponent();
        InitializeAppTest();
    }

    public void InitializeAppTest()
    {
        You = new User();
        You.Nickname = "You";
        You.IsMe = true;
        You.AvatarUrl = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcT_F3VeFCafw_EKYMTrxGhZW6-QI0fxusvecw&s";
        You.BorderColor = new SolidColorBrush(Colors.DeepSkyBlue);

        listOfChats = new ObservableDictionary<int, PrivateChat>();

        listOfChats.DictionaryChanged += () => ShowChats();
    }
    public void CreateTestUsers()
    {
        User Pisulkin;
        Pisulkin = new User();
        Pisulkin.Nickname = "Timur Masturbekov";
        Pisulkin.BorderColor = new SolidColorBrush(Colors.Fuchsia);
        Pisulkin.AvatarUrl = "https://st4.depositphotos.com/3584053/21809/i/1600/depositphotos_218097352-stock-photo-african-peoples-beauty-concept-macho.jpg";
        
        listOfChats.Add(ChatID, new PrivateChat(Pisulkin, ChatID));
        ChatID++;
        
        User Kakashkin;
        Kakashkin = new User();
        Kakashkin.Nickname = "Igor Jumabaev";
        Kakashkin.BorderColor = new SolidColorBrush(Colors.Firebrick);
        Kakashkin.AvatarUrl = "https://cdn.weasyl.com/static/media/c8/c2/c7/c8c2c7ac23c2b0e546e75af3417d16f12f7af7cb2be79958f8791e27746ea788.png";
        
        listOfChats.Add(ChatID, new PrivateChat(Kakashkin, ChatID));
        ChatID++;
    }
    public void ShowChats()
    {
        PrivateChatsStackPanel.Children.Clear();
        foreach (var chat in listOfChats)
        {
            var ChatBorder = new Border
            {
                Margin = new Thickness(10),
                BorderBrush = chat.Value.Companion.BorderColor,
                BorderThickness = new Thickness(2),
                Height = 50,
                Name = chat.Key.ToString(), 
                Child = new TextBlock
                {
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(10),
                    Text = "Chat with " + chat.Value.Companion.Nickname 
                },
            };
            var chatId = chat.Key;
            var chatData = chat.Value;

            ChatBorder.PointerPressed += (sender, e) => FindChat(chatId);
            
            PrivateChatsStackPanel.Children.Add(ChatBorder);
        }
    }
    private void FindChat(int chatID)
    {
        foreach (var chat in listOfChats)
        {
            if (chat.Key == chatID)
            {
                OpenedChat = chat;
                OpenChat();
            }
        }
    }

    private void OpenChat()
    {
        PrivateChatsStackPanel.IsVisible = false;
        ChatGrid.IsVisible = true;

        foreach (var message in OpenedChat.Value.messages)
        {
            MessagesStackPanel.Children.Add(CreateMessageUI(message));
        }
        
        TopAvatarImage.Child = CreateAvatar(OpenedChat.Value.Companion, 30, 30);
        ChatWithTextBlock.Text = "Chat with " + OpenedChat.Value.Companion.Nickname;
    }

    private void OpenSettingsWindow_Click(object sender, RoutedEventArgs e)
    {
        var settingsWindow = new SettingsWindow();
        settingsWindow.Show();
    }

    private void OpenListOfPrivateChats(object? sender, PointerPressedEventArgs e)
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
        var message = new TextMessage(You, MessageInput.Text, 1);
        MessagesStackPanel.Children.Add(CreateMessageUI(message));
        OpenedChat.Value.messages.Add(message);
        MessageInput.Clear();
    }
    private void GetMessageTest(object? sender, RoutedEventArgs e)
    {
        var message = new TextMessage(OpenedChat.Value.Companion, MessageInput.Text, 1);
        MessagesStackPanel.Children.Add(CreateMessageUI(message));
        OpenedChat.Value.messages.Add(message);
        MessageInput.Clear();
    }
    private StackPanel CreateMessageUI(Message message)
    {
        var messageContainer = new StackPanel 
        { 
            Orientation = Orientation.Horizontal,
            Margin = new Thickness(0, 5, 0, 0),
            HorizontalAlignment = (message.Sender.IsMe ? HorizontalAlignment.Right : HorizontalAlignment.Left)
        };

        if (!message.Sender.IsMe)
        {
            messageContainer.Children.Add(CreateAvatar(message.Sender));
        }
        // Контент сообщения
        var content = message switch
        {
            TextMessage textMsg => CreateTextMessageContent(textMsg),
            // CodeMessage codeMsg => CreateCodeMessageContent(codeMsg)
        };

        messageContainer.Children.Add(content);
        
        if (message.Sender.IsMe)
        {
            messageContainer.Children.Add(CreateAvatar(message.Sender));
        }
        return messageContainer;
    }
    private Border CreateAvatar(User user, int width = 40, int height = 40)
    {
        var avatarImage = new Image();
        LoadAvatar(avatarImage, user.AvatarUrl);

        return new Border
        {
            Width = width,
            Height = height,
            VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(0, 0, 5, 0),
            CornerRadius = new CornerRadius(20),
            ClipToBounds = true,
            Child = avatarImage
        };
    }
    private Border CreateTextMessageContent(TextMessage message)
    {
        return new Border
        {
            HorizontalAlignment = (message.Sender.IsMe ? HorizontalAlignment.Right : HorizontalAlignment.Left) ,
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
                        HorizontalAlignment = (message.Sender.IsMe ? HorizontalAlignment.Right : HorizontalAlignment.Left)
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
    private async void LoadAvatar(Image avatar,string RequestURL)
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
            avatar.Source = CreatePlaceholderImage(40, 40, Colors.LightGray);
        }
    }
    private Bitmap CreatePlaceholderImage(int width, int height, Color color)
    {
        var writeableBitmap = new WriteableBitmap(
            new PixelSize(width, height), 
            new Vector(96, 96), 
            PixelFormat.Bgra8888);
    
        using (var lockContext = writeableBitmap.Lock()) {}
    
        return writeableBitmap;
    }
}

