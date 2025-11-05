using MessengerAPI.Models;

namespace MessengerAPI.Factories;

public interface IUsersFactory
{
    public User CreateUser(string nickName, string avatar, List<Chat> Chats = null);
}

public class UsersFactory : IUsersFactory
{
    private readonly IUserFactory _userFactory;

    public UsersFactory(IUserFactory userFactory) =>
        _userFactory = userFactory;
    
    public User CreateUser(string nickName, string avatar, List<Chat> Chats = null) => 
        _userFactory.CreateUser(nickName, avatar, Chats);
}