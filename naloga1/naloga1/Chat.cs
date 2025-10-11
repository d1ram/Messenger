using System.Collections.Generic;

namespace naloga1;

public interface Chat
{
    public List<Message> messages { get; set; }

    public int ID { get; set; }
}

public class PrivateChat : Chat
{
    public User Companion { get; set; }
    public List<Message> messages { get; set; }
    public int ID { get; set; }

    public string Avatar { get; set; }

    public PrivateChat(User companion, int ID) 
    {
        Companion = companion;
        messages = new List<Message>();
        Avatar = null;
        ID = ID;
    }
}

public class GroupChat : Chat
{
    public List<Message> messages { get; set; }
    public List<User> Companions { get; set; }
    public int ID { get; set; }

    public GroupChat(List<User> companions, int ID) 
    {
        Companions = companions;
        messages = new List<Message>();
        ID = ID;
    }
}