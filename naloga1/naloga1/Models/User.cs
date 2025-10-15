using System;
using System.Collections.ObjectModel;
using Avalonia.Media;

namespace naloga1;

public interface IUser
{
    public string Nickname { get; }
    public int ID { get; }
    public string AvatarUrl { get; }
    public ObservableCollection<int> ChatIDs { get; }

    public void AddChatToUser(int chatId);
    public void RemoveChatFromUser(int chatId);
}
public class User : IUser
{
    public string Nickname { get; private set; } = string.Empty;
    public int ID { get; private set; }
    public string AvatarUrl { get; set; } 
    public ObservableCollection<int> ChatIDs { get; private set; }
    public event Action UserCreated;

    public User(string nickname, string avatarUrl, int id)
    {
        ID = id;
        Nickname = nickname;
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

    public void AddChatToUser(int chatId) => ChatIDs.Add(chatId);

    public void RemoveChatFromUser(int chatId) => ChatIDs.Remove(chatId);

    public bool CheckIfChatIsAssigned(int chatID) => ChatIDs.Contains(chatID);
}