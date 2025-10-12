using System;
using System.Collections.ObjectModel;
using Avalonia.Media;

namespace naloga1;

public class User
{
    public string Nickname { get; set; } = string.Empty;
    public int ID { get; private set; }
    public SolidColorBrush BorderColor { get; set; } = new SolidColorBrush(Colors.Gray);
    public string AvatarUrl { get; set; } 
    public ObservableCollection<int> ChatIDs { get; set; }

    public event Action UserCreated;
    public event Action<int> ChatsEdited;

    public User(string nickname, SolidColorBrush borderColor, string avatarUrl, int id)
    {
        ID = id;
        Nickname = nickname;
        BorderColor = borderColor;
        AvatarUrl = avatarUrl;
        ChatIDs = new ObservableCollection<int>();
        UserCreated?.Invoke();
    }

    public User()
    {
        AvatarUrl = string.Empty;
        ChatIDs = new ObservableCollection<int>();
        UserCreated?.Invoke();
    }

    public void AddChatToUser(int chatId)
    {
        ChatIDs.Add(chatId);
        // ChatsEdited.Invoke(chatId);
    }

    public void RemoveChatFromUser(int chatId)
    {
        ChatIDs.Remove(chatId);
        // ChatsEdited.Invoke(chatId);
    }

    public bool CheckIfChatIsAssigned(int chatID)
    {
        return ChatIDs.Contains(chatID);
    }

    ~User()
    {
        foreach (var chatId in ChatIDs)
        {
            App.ChatService.RemoveChat(chatId);
        }
    }
}