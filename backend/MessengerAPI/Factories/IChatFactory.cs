using MessengerAPI.Models;
namespace MessengerAPI.Factories;

public interface IChatFactory
{
    Chat CreateChat(List<User> participants);
}

public class PrivateChatFactory : IChatFactory
{
    public Chat CreateChat(List<User> participants)
    {
        var newChat = new PrivateChat();
        newChat.Users = participants;
        newChat.Name = participants[0].NickName + participants[1].NickName;
        return newChat;
    }
}