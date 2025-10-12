using System.Collections.Generic;

namespace naloga1;

public class ChatContainer // Имитация сервера
{
    public ObservableDictionary<int, PrivateChat> Chats { get; private set; }

    public ChatContainer()
    {
        Chats = new ObservableDictionary<int, PrivateChat>();
    }

    public void AddChat(int ID, PrivateChat chat)
    {
        Chats.Add(ID, chat);
    }
    
    public void RemoveChat(int ID)
    {
        Chats.Remove(ID);
    }
}