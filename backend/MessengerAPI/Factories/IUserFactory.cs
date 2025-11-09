using MessengerAPI.Models;

namespace MessengerAPI.Factories;

public interface IUserFactory
{
    public User CreateUser(string nickName, string avatar, List<Chat> Chats = null);
}

public class UserFactory : IUserFactory
{
    public User CreateUser(string nickName, string avatar, List<Chat> Chats = null)
    {
        var newUser = new StandartUser();
        newUser.NickName = nickName;
        newUser.AvatarUrl = avatar;
        newUser.Chats = Chats ?? new List<Chat>();
        return newUser;
    }
}