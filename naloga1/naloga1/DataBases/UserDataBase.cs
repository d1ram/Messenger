using System.Linq;

namespace naloga1;

public interface IUserDataBase
{
    bool Contains(int userID);
    bool Contains(string nickName);
    IUser GetUser(int userID);
    IUser GetUser(string nickName);
    void AddUser(IUser user);
    void RemoveUser(int userID);
}
public class UserDataBase : IUserDataBase
{
    public ObservableDictionary<int, IUser> Users { get; private set; }

    public UserDataBase() => Users = new ObservableDictionary<int, IUser>();

    public bool Contains(int userId) => Users.ContainsKey(userId);
    public bool Contains(string nickName) => Users.Values.Any(user => user.Nickname == nickName);
    public IUser GetUser(int userId) => Users.TryGetValue(userId, out var user) ? user : null;
    public IUser GetUser(string nickName) => Users.Values.FirstOrDefault(user => user.Nickname == nickName);
    public void AddUser(IUser user)
    {
        if (!Contains(user.ID))
            Users.Add(user.ID, user);
    }
    public void RemoveUser(int userId) => Users.Remove(userId);
}