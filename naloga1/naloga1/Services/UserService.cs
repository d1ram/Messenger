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
        UserChanged?.Invoke(user);
    }

    public bool Login(string nickName)
    {
        foreach (var name in App.UserDataBase.Users.Values)
        {
            if (nickName == name.Nickname)
            {
                CurrentUser = name;
                UserChanged?.Invoke(name);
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
    
    public void CreateTestUsers() // TEST FUNCTION
    {
        App.UserService.CreateUser("Masturbek", new SolidColorBrush(Colors.Fuchsia), "https://st4.depositphotos.com/3584053/21809/i/1600/depositphotos_218097352-stock-photo-african-peoples-beauty-concept-macho.jpg");
        
        App.UserService.CreateUser("Igor", new SolidColorBrush(Colors.Firebrick), "https://cdn.weasyl.com/static/media/c8/c2/c7/c8c2c7ac23c2b0e546e75af3417d16f12f7af7cb2be79958f8791e27746ea788.png");
        
        App.UserService.CreateUser("Malika", new SolidColorBrush(Colors.Gold), "https://cdn.weasyl.com/static/media/c8/c2/c7/c8c2c7ac23c2b0e546e75af3417d16f12f7af7cb2be79958f8791e27746ea788.png");
        
        App.ChatService.CreatePrivateChat(App.UserService.GetUser("Masturbek"), App.UserService.GetUser("Igor")); // Timur <-> Igor
        App.ChatService.CreatePrivateChat(App.UserService.GetUser("Masturbek"), App.UserService.GetUser("Malika")); // Timur <-> Malika
        App.ChatService.CreatePrivateChat(App.UserService.GetUser("Malika"), App.UserService.GetUser("Igor")); // Malika <-> Igor
    }
}
