using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Avalonia.Media;
using naloga1.Factories;

namespace naloga1;

public interface IUserService
{
    public Action<IUser> UserChanged { get; set; }
    public Action<ObservableCollection<int>> OnUserDeleted { get; set; }
    public bool RegisterUser(string nickName, string avatarUrl);
    public void AddChatIDtoUser(int chatID, List<int> usersIds);
    public void RemoveChatFromUser(int chatId, List<IUser> users);
    public IUser CurrentUser { get; }
    public IUser GetUser(int userId);
    public IUser GetUser(string nickName);
    public void DeleteUser(int userId);
    public bool Login(string nickName);
    public IUser CreateUser(string nickName, string avatar);
}
public class UserService : IUserService
{
    public IUser CurrentUser { get; private set; }
    private UserDataBase _userDataBase;
    private IUsersFactory _usersFactory;
    public Action<IUser> UserChanged { get; set; }
    
    public Action<ObservableCollection<int>> OnUserDeleted { get; set; }
    public UserService(UserDataBase userDataBase, IUsersFactory usersFactory)
    {
        _userDataBase = userDataBase;

        _usersFactory = usersFactory;
    }
    public bool RegisterUser(string nickName, string avatarUrl)
    {
        if (!_userDataBase.Contains(nickName))
        {
            _userDataBase.AddUser(CreateUser(nickName, avatarUrl));
            return true;
        }

        return false;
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

    public IUser CreateUser(string nickName, string avatar)
    {
        var user = _usersFactory.CreateUser(nickName, avatar);
        return user;
    }

    public void DeleteUser(int userId) // <- ТОЛЬКО ДЛЯ PRIVATE CHATS
    {
        var tempIdCollection = _userDataBase.GetUser(userId).ChatIDs;
        _userDataBase.RemoveUser(userId);
        OnUserDeleted?.Invoke(tempIdCollection);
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

    public void RemoveChatFromUser(int chatId, List<IUser> users)
    {
        foreach (var user in users)
        {
            if (user != null)
                user.RemoveChatFromUser(chatId);
        }
    }
}
