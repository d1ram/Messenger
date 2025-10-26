using System.Linq;

namespace naloga1;

public class UserDataBase
{
    public ObservableDictionary<int, IUser> Users { get; private set; }
    private ObservableDictionary<string, IUser> _usersByNickName;

    public UserDataBase()
    {
        Users = new ObservableDictionary<int, IUser>();
        _usersByNickName = new ObservableDictionary<string, IUser>();
    }
    

    public bool Contains(int userId) => Users.ContainsKey(userId);
    public bool Contains(string nickName) => _usersByNickName.ContainsKey(nickName);
    public IUser GetUser(int userId) => Users.TryGetValue(userId, out var user) ? user : null;
    public IUser GetUser(string nickName) => _usersByNickName.TryGetValue(nickName, out var user) ? user : null;

    public void AddUser(IUser user)
    {
        if (!Contains(user.ID))
        {
            Users.Add(user.ID, user);
            _usersByNickName.Add(user.Nickname, user);
        }
    }

    public void RemoveUser(int userId)
    {
        var userToDelete = GetUser(userId);
        
        _usersByNickName.Remove(userToDelete.Nickname);
        Users.Remove(userId);
    } 
}