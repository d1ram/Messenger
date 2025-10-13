namespace naloga1;

public class UserDataBase
{
    public ObservableDictionary<int, User> Users { get; private set; }

    public UserDataBase()
    {
        Users = new ObservableDictionary<int, User>();
    }

    public bool FindUser(int userID)
    {
        return Users.ContainsKey(userID);
    }

    public void AddUserToBase(User user)
    {
        if (!FindUser(user.ID))
            Users.Add(user.ID, user);
    }

    public void RemoveUser(int chatID)
    {
        Users.Remove(chatID);
    }
}