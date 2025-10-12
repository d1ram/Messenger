using System;
using Avalonia.Media;

namespace naloga1;

public class UserService
{
    public User CurrentUser { get; private set; }
    private int _userId;

    public UserService()
    {
        _userId = 0;
    }
    public event Action<User> UserChanged;
    public void RegisterUser(User user)
    {
        App.UserDataBase.AddUserToBase(user);
        CurrentUser = user;
        UserChanged.Invoke(user);
    }

    public bool Login(string nickName)
    {
        foreach (var name in App.UserDataBase.Users.Values)
        {
            if (nickName == name.Nickname)
            {
                CurrentUser = name;
                UserChanged.Invoke(name);
                return true;
            } 
        }
        return false;
    }
    public void CreateUser(string nickName, SolidColorBrush color, string avatarURL)
    {
        var newUser = new User();
        try
        {
            newUser = new User(nickName, color, avatarURL, _userId);
        }
        catch (Exception er)
        {
            newUser = new User(nickName, new SolidColorBrush(Colors.DodgerBlue), avatarURL, _userId);
        }

        _userId++;
        App.UserDataBase.AddUserToBase(newUser);
    }
    public void DeleteUser(int userID)
    {
        App.UserDataBase.RemoveUser(userID);
    }

    public User GetUser(int userID)
    {
        return App.UserDataBase.Users[userID];
    }
    public User GetUser(string nickName)
    {
        foreach (var user in App.UserDataBase.Users)
        {
            if (user.Value.Nickname == nickName)
                return user.Value;
        }

        return new User();
    }
}
