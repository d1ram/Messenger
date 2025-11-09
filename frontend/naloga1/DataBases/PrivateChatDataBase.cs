using System.Linq;

namespace naloga1;
public class PrivateChatDataBase // Имитация сервера
{
    public ObservableDictionary<int, IChat> Chats { get; private set; }

    public PrivateChatDataBase() => Chats = new ObservableDictionary<int, IChat>();
    public void AddChat(int chatId, IChat chat) => Chats.Add(chatId, chat);
    public void RemoveChat(int chatId) => Chats.Remove(chatId);
    public bool Contains(int chatId) => Chats.ContainsKey(chatId);
    public IChat GetChat(int chatId) => Chats.FirstOrDefault(c => c.Key == chatId).Value;

    public IChat GetChat(IUser user1, IUser user2)
    {
        foreach (var chat in Chats.Values)
        {
            if (chat.Participants.Contains(user1) && chat.Participants.Contains(user2))
            {
                return chat;
            }
        }

        return null;
    }
}