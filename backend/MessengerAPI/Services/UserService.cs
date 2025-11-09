using System.Collections.ObjectModel;
using MessengerAPI.Models;
using MessengerAPI.Data;
using MessengerAPI.Factories;
using Microsoft.EntityFrameworkCore;

namespace MessengerAPI.Services;

public class UserService
{
    private AppDbContext _context; // UserDataBase
    private IUsersFactory _usersFactory;
    
    public UserService(AppDbContext userDataBase, IUsersFactory usersFactory)
    {
        _context = userDataBase;

        _usersFactory = usersFactory;
    }
    public User CreateUser(string nickName, string avatar)
    {
        var newUser = _usersFactory.CreateUser(nickName, avatar);
        _context.Add(newUser);
        _context.SaveChanges();
        return newUser;
    }

    public bool DeleteUser(int userId)
    {
        var user = _context.Users.Find(userId);
        if (user == null)
            return false;
        _context.Remove(user);
        _context.SaveChanges();
        return true;
    }

    public User GetUserById(int userId)
    {
        return _context.Users
            .Include(u => u.Chats)
            .FirstOrDefault(u => u.Id == userId);
    }
    
    public List<User> GetUsersById(List<int> usersIds)
    {
        return _context.Users
            .Where(u => usersIds.Contains(u.Id))
            .ToList();
    }
    
    public User GetUserByNickname(string nickName)
    {
        return _context.Users
            .Include(u => u.Chats)
            .FirstOrDefault(u => u.NickName == nickName);
    }
    
    public void AddChatToUser(Chat chat, List<int> usersIds)
    {
        var users = _context.Users
            .Where(u => usersIds.Contains(u.Id))
            .ToList();
        
        foreach (var user in users)
        {
            if (!user.Chats.Contains(chat))
                user.Chats.Add(chat);
        }

        _context.SaveChanges();
    }

    public User GetCompanion(ICollection<User> participants, int id)
    {
        foreach (var user in participants)
        {
            if (id != user.Id)
            {
                return user;
            }
        }

        return null;
    }

    public void SaveChanges() => _context.SaveChanges();
}