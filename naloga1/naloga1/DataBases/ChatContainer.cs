using System.Linq;

namespace naloga1;

public interface IChatDataBase
{
    public void AddChat(int chatId, IChat chat);
    public void RemoveChat(int chatId);
    public bool Contains(int chatId);
    public IChat GetChat(int chatId);
}
public class PrivateChatDataBase : IChatDataBase // Имитация сервера
{
    public ObservableDictionary<int, IChat> Chats { get; private set; }

    public PrivateChatDataBase() => Chats = new ObservableDictionary<int, IChat>();
    public void AddChat(int chatId, IChat chat) => Chats.Add(chatId, chat);
    public void RemoveChat(int chatId) => Chats.Remove(chatId);
    public bool Contains(int chatId) => Chats.ContainsKey(chatId);
    public IChat GetChat(int chatId) => Chats.FirstOrDefault(c => c.Key == chatId).Value;
}