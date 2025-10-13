using System.Collections.Generic;
using System.Linq;

namespace naloga1;

public interface IChat
{
    IReadOnlyCollection<Message> Messages { get;}
    int ID { get; }

    void AddMessage(Message message);
    void ClearMessages();
}

public class PrivateChat : IChat
{
    public List<User> Participants { get; set; } = new();
    private List<Message> _messages { get; set; }
    public IReadOnlyCollection<Message> Messages => _messages.AsReadOnly();
    public int ID { get; private set; }
    public string Avatar { get; set; }
    public PrivateChat(User user1, User user2, int id)
    {
        Participants = new List<User>();
        Participants.AddRange(user1, user2);
        _messages = new List<Message>();
        Avatar = user2.AvatarUrl;
        ID = id;

        foreach (var user in Participants)
        {
            user.AddChatToUser(ID);
        }
    }

    public void AddMessage(Message message)
    {
        _messages.Add(message);
    }

    public User GetCompanion(User user)
    {
        return Participants.FirstOrDefault(p => p.ID != user.ID);
    }

    public void ClearMessages()
    {
        _messages.Clear();
    }

    ~PrivateChat()
    {
        foreach (var user in Participants)
        {
            user.RemoveChatFromUser(ID);
        }
    }
}

public class GroupChat : IChat
{
    private List<Message> _messages { get; set; }
    public IReadOnlyCollection<Message> Messages => _messages.AsReadOnly();
    public List<User> Companions { get; set; }
    public int ID { get; private set; }

    public GroupChat(List<User> companions, int ID) 
    {
        Companions = companions;
        _messages = new List<Message>();
        ID = ID;
    }
    
    public void AddMessage(Message message)
    {
        _messages.Add(message);
    }

    public void ClearMessages()
    {
        _messages.Clear();
    }
}