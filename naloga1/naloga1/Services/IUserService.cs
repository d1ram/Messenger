using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Media;
using naloga1.Factories;

namespace naloga1;

public interface IUserService
{
    public Action<IUser> UserChanged { get; set; }
    public void RegisterUser(IUser user);
    public void AddChatIDtoUser(int chatID, List<int> usersIds);
    public IUser CurrentUser { get; }
    public IUser GetUser(int userId);
    public IUser GetUser(string nickName);
    public void DeleteUser(int userId);
    public bool Login(string nickName);
    public void CreateUser(string nickName, string avatar);
}
public class UserService : IUserService
{
    public IUser CurrentUser { get; private set; }
    private IUserDataBase _userDataBase;
    private IUsersFactory _usersFactory;

    public Action<int> OnUserDeleted;
    public Action<IUser> UserChanged { get; set; }
    public UserService(IUserDataBase userDataBase, IUsersFactory usersFactory)
    {
        _userDataBase = userDataBase;

        _usersFactory = usersFactory;
    }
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
}
