using System;

namespace naloga1;

public class UserService
{
    public User CurrentUser { get; private set; }
    
    public event Action<User> UserChanged;
    public void RegisterUser(User user)
    {
        CurrentUser = user;
        UserChanged.Invoke(user);
    }
}
