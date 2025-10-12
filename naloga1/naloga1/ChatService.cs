using System;
using System.Collections.ObjectModel;
using System.Linq;
using Avalonia.Media;

namespace naloga1;

public class ChatService
{
    private UserService _userService { get; }
    private int _nextChatId = 1;
    public event Action<PrivateChat> ChatCreated;
    public event Action<PrivateChat> ChatRemoved;
    public event Action<PrivateChat> ChatOpened;
    
    public ChatService(UserService userService)
    {
        _userService = userService;
    }
    public void CreatePrivateChat(User user)
    {
        var chat = new PrivateChat(_userService.CurrentUser, user, _nextChatId++);
        App.ChatContainer.AddChat(chat.ID, chat);
        ChatCreated?.Invoke(chat);
    }
    public void CreatePrivateChat(User user1, User user2)
    {
        var chat = new PrivateChat(user1, user2, _nextChatId++);
        App.ChatContainer.AddChat(chat.ID, chat);
        ChatCreated?.Invoke(chat);
    }
    
    public void RemoveChat(int chatId)
    {
        var chat = App.ChatContainer.Chats.FirstOrDefault(c => c.Key == chatId);
        if (chat.Value != null)
        {
            App.ChatContainer.Chats.Remove(chatId);
            ChatRemoved?.Invoke(chat.Value);
        }
    }
    
    public PrivateChat GetChat(int chatId)
    {
        return App.ChatContainer.Chats.FirstOrDefault(c => c.Key == chatId).Value;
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
}
