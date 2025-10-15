using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace naloga1.UI;

public interface IChatUiService
{
    public StackPanel CreateMessageUI(IMessage message);
    public Border CreateChatBorder(IUser user);
    public Border CreateAvatar(IUser user, int width = 40, int height = 40);
    public void SetCurrentUser(IUser user);
}

public class ChatUiService : IChatUiService
{
    private IAvatarService _avatarService;
    private IUser _currentUser;
    private IMessageUiService _messageUiService;

    public ChatUiService(IAvatarService avatarService, IMessageUiService messageUiService)
    {
        _avatarService = avatarService;
        _messageUiService = messageUiService;
    }

    public void SetCurrentUser(IUser user)
    {
        _messageUiService.SetCurrentUser(user);
        _currentUser = user;
    }

    private bool IsCurrentUser(IUser user) => _currentUser.ID == user.ID;

    public Border CreateChatBorder(IUser user)
    {
        var border = CreateAvatar(user);
        var chatBorder = new Border // Список чатов BORDER
        { // <- TODO Нужно сделать так, чтобы создание UI было не в виде кода, а через classses. внутри уже этих классов прописывать логику
            Margin = new Thickness(2),
            BorderThickness = new Thickness(1),
            BorderBrush = SolidColorBrush.Parse("#252422"),
            Height = 50,
            Name = user.Nickname, 
            Child = new StackPanel()
            {
                VerticalAlignment = VerticalAlignment.Center,
                Orientation = Orientation.Horizontal,
                Margin = new Thickness(10),
                Children =
                {
                    border,
                    new TextBlock()
                    {
                        Text = user.Nickname
                    }
                }
            },
        };

        return chatBorder;
    }

    public StackPanel CreateMessageUI(IMessage message)
    {
        var messageContainer = new StackPanel 
        { 
            Orientation = Orientation.Horizontal,
            Margin = new Thickness(0, 5, 0, 0),
            HorizontalAlignment = (IsCurrentUser(message.Sender) ? HorizontalAlignment.Right : HorizontalAlignment.Left)
        };

        if (!IsCurrentUser(message.Sender))
        {
            messageContainer.Children.Add(CreateAvatar(message.Sender));
        }
        // Контент сообщения
        var content = message switch
        {
            TextMessage textMsg => _messageUiService.CreateTextMessageContent(textMsg),
            CodeMessage codeMsg => _messageUiService.CreateCodeMessageContent(codeMsg)
        };

        content.Classes.Add(IsCurrentUser(message.Sender) ? "App_Content_Chat_MyMessage" : "App_Content_Chat_UserMessage");

        messageContainer.Children.Add(content);
        
        if (IsCurrentUser(message.Sender))
        {
            messageContainer.Children.Add(CreateAvatar(message.Sender));
        }
        return messageContainer;
    }
    
    public Border CreateAvatar(IUser user, int width = 40, int height = 40)
    {
        var avatarImage = new Image();
        _avatarService.LoadAvatar(avatarImage, user.AvatarUrl);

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
}