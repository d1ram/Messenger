using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Media;
using naloga1.Factories;

namespace naloga1;

public interface IUserService
{
    public void RegisterUser(IUser user);
    public void AddChatIDtoUser(int chatID, List<int> usersIds);
    public IUser CurrentUser { get; }
    public IUser GetUser(int userId);
    public void DeleteUser(int userId);
}
public class UserService : IUserService
{
    public IUser CurrentUser { get; private set; }
    private IUserDataBase _userDataBase;
    private IUsersFactory _usersFactory;

    public Action<int> OnUserDeleted;

    public UserService(IUserDataBase userDataBase, IUsersFactory usersFactory)
    {
        _userDataBase = userDataBase;

        _usersFactory = usersFactory;
    }
    public event Action<IUser> UserChanged;
    public void RegisterUser(IUser user)
    {
        _userDataBase.AddUser(user);
        
        CurrentUser = user;
        UserChanged?.Invoke(user);
    }
    public bool Login(string nickName)
    {
        if (_userDataBase.Contains(nickName))
        {
            var user = _userDataBase.GetUser(nickName);
            CurrentUser = user;
            UserChanged?.Invoke(user);
            return true;
        }

        return false;
    }
    public void CreateUser(string nickName, string avatar) =>
        _userDataBase.AddUser(_usersFactory.CreateUser(nickName, avatar));
    
    public void DeleteUser(int userId) // <- ТОЛЬКО ДЛЯ PRIVATE CHATS
    {
        _userDataBase.RemoveUser(userId);
        OnUserDeleted?.Invoke(userId);
    }
    public IUser GetUser(int userID) => _userDataBase.GetUser(userID);
    public IUser GetUser(string nickName) => _userDataBase.GetUser(nickName);
    public void AddChatIDtoUser(int chatID, List<int> usersIds)
    {
        foreach (var userId in usersIds)
        {
            _userDataBase.GetUser(userId).AddChatToUser(chatID);
        }
    }
    
    public void CreateTestUsers() // TEST FUNCTION - ДОБАВИТЬ В ДРУГОЙ ФАЙЛ
    {
        CreateUser("Masturbek", "https://st4.depositphotos.com/3584053/21809/i/1600/depositphotos_218097352-stock-photo-african-peoples-beauty-concept-macho.jpg");
        
        CreateUser("Igor", "https://cdn.weasyl.com/static/media/c8/c2/c7/c8c2c7ac23c2b0e546e75af3417d16f12f7af7cb2be79958f8791e27746ea788.png");
        
        CreateUser("Malika", "https://cdn.weasyl.com/static/media/c8/c2/c7/c8c2c7ac23c2b0e546e75af3417d16f12f7af7cb2be79958f8791e27746ea788.png");
        
        // App.PrivateChatService.CreatePrivateChat([GetUser("Masturbek"), GetUser("Igor")]); // Timur <-> Igor
        // App.PrivateChatService.CreatePrivateChat([GetUser("Masturbek"), GetUser("Malika")]); // Timur <-> Malika
        // App.PrivateChatService.CreatePrivateChat([GetUser("Malika"), GetUser("Igor")]); // Malika <-> Igor
    }
}
