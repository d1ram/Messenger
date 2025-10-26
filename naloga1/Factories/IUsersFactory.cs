using System;

namespace naloga1.Factories;

public interface IUsersFactory
{
    public IUser CreateUser(string nickName, string avatar);
}

public class UsersFactory : IUsersFactory
{
    private readonly IUserFactory _userFactory;
    private readonly Random _randomIdGenerator;

    public UsersFactory(IUserFactory userFactory)
    {
        _userFactory = userFactory;
        _randomIdGenerator = new Random();
    }
    
    private int GenerateId() => _randomIdGenerator.Next();

    public IUser CreateUser(string nickName, string avatar) => _userFactory.CreateUser(nickName, avatar, GenerateId());
}