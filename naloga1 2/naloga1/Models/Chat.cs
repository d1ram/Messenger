using System;
using System.Collections.Generic;
using System.Linq;

namespace naloga1;

public interface IChat
{
    IReadOnlyCollection<IMessage> Messages { get;}
    int ID { get; }
    public List<IUser> Participants { get; }

    void AddMessage(IMessage message);
    void ClearMessages();
}

public class PrivateChat : IChat
{
    public List<IUser> Participants { get; set; }
    private List<IMessage> _messages { get; set; }
    public IReadOnlyCollection<IMessage> Messages => _messages.AsReadOnly();
    public int ID { get; private set; }
    public string Avatar { get; set; }
    public Action<int> ChatCreated;
    public PrivateChat(IUser user1, IUser user2, int id)
    {
        Participants = new List<IUser>();
        Participants.AddRange(user1, user2);
        _messages = new List<IMessage>();
        Avatar = "";
        ID = id;

        var _usersIdTemp = new List<int>();
        _usersIdTemp.AddRange(user1.ID, user2.ID);
        
        ChatCreated?.Invoke(ID); // <- не забыть подписаться
    }

    public void AddMessage(IMessage message) => _messages.Add(message);

    public IUser GetCompanion(IUser user) => Participants.FirstOrDefault(p => p.ID != user.ID);

    public void ClearMessages() => _messages.Clear();
}

public class GroupChat : IChat
{
    private List<IMessage> _messages { get; set; }
    public IReadOnlyCollection<IMessage> Messages => _messages.AsReadOnly();
    public List<IUser> Participants { get; set; }
    public int ID { get; private set; }

    public GroupChat(List<IUser> companions, int ID) 
    {
        Participants = companions;
        _messages = new List<IMessage>();
        ID = ID;
    }
    
    public void AddMessage(IMessage message)
    {
        _messages.Add(message);
    }

    public void ClearMessages()
    {
        _messages.Clear();
    }
}