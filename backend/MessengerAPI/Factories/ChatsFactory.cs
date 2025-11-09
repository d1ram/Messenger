using MessengerAPI.Models;

namespace MessengerAPI.Factories;

public interface IChatsFactory
{
    Chat CreateChat(List<User> participant);
}

public class ChatsFactory : IChatsFactory
{
    private readonly PrivateChatFactory _privateChatFactory;

    public ChatsFactory(PrivateChatFactory privateChatFactory)
    {
        _privateChatFactory = privateChatFactory;
    }
    public Chat CreateChat(List<User> participant) => _privateChatFactory.CreateChat(participant);
}