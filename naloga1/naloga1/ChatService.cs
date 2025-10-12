using System;
using System.Collections.ObjectModel;
using System.Linq;
using Avalonia.Media;

namespace naloga1;

public class ChatService
{
    private readonly UserService _userService;
    private int _nextChatId = 1;
    
    public ObservableCollection<PrivateChat> Chats { get; } = new();
    public event Action<PrivateChat> ChatCreated;
    public event Action<PrivateChat> ChatRemoved;
    public event Action<PrivateChat> ChatOpened;
    
    public ChatService(UserService userService)
    {
        _userService = userService;
    }
    
    public void CreatePrivateChat(string userName, string color, string avatarUrl)
    {
        var newUser = CreateUser(userName, color, avatarUrl);
        var chat = new PrivateChat(newUser, _nextChatId++);
        
        Chats.Add(chat);
        ChatCreated?.Invoke(chat);
    }
    
    public void CreatePrivateChat(User user)
    {
        var chat = new PrivateChat(user, _nextChatId++);
        Chats.Add(chat);
        ChatCreated?.Invoke(chat);
    }
    
    public void RemoveChat(int chatId)
    {
        var chat = Chats.FirstOrDefault(c => c.ID == chatId);
        if (chat != null)
        {
            Chats.Remove(chat);
            ChatRemoved?.Invoke(chat);
        }
    }
    
    public PrivateChat GetChat(int chatId)
    {
        return Chats.FirstOrDefault(c => c.ID == chatId);
    }
    
    public void OpenChat(int chatId)
    {
        var chat = GetChat(chatId);
        if (chat != null)
        {
            ChatOpened?.Invoke(chat);
        }
    }
    
    public void SendTextMessage(int chatId, User sender, string text)
    {
        var chat = GetChat(chatId);
        if (chat != null)
        {
            var message = new TextMessage(sender, text, chatId);
            chat.AddMessage(message);
        }
    }
    public void SendTextMessage(int chatId, Message message)
    {
        var chat = GetChat(chatId);
        if (chat != null)
        {
            chat.AddMessage(message);
        }
    }
    
    public void SendCodeMessage(int chatId, User sender, string code, string language)
    {
        var chat = GetChat(chatId);
        if (chat != null)
        {
            var message = new CodeMessage(sender, code, language, chatId);
            chat.AddMessage(message);
        }
    }
    
    private User CreateUser(string userName, string color, string avatarUrl)
    {
        try
        {
            return new User(userName, SolidColorBrush.Parse(color), avatarUrl);
        }
        catch
        {
            return new User(userName, new SolidColorBrush(Colors.ForestGreen), avatarUrl);
        }
    }
}
