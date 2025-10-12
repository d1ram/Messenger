using System.Collections.Generic;

namespace naloga1;

public interface Chat
{
    IReadOnlyCollection<Message> Messages { get;}
    int ID { get; }

    void AddMessage(Message message);
    void ClearMessages();
}

public class PrivateChat : Chat
{
    public User Companion { get; set; }
    private List<Message> _messages { get; set; }
    public IReadOnlyCollection<Message> Messages => _messages.AsReadOnly();
    public int ID { get; private set; }
    public string Avatar { get; set; }
    public PrivateChat(User companion, int ID) 
    {
        Companion = companion;
        _messages = new List<Message>();
        Avatar = null;
        this.ID = ID;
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

public class GroupChat : Chat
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