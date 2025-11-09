namespace naloga1.Factories;

public interface IUserFactory
{
    public IUser CreateUser(string nickName, string avatar, int id);
}

public class UserFactory : IUserFactory
{
    public IUser CreateUser(string nickName, string avatar, int id) => new User(nickName, avatar, id);
}