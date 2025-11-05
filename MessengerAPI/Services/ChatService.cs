using MessengerAPI.Data;
using MessengerAPI.Dto;
using MessengerAPI.Factories;
using MessengerAPI.Models;
using Microsoft.EntityFrameworkCore;
using naloga1.Dto;

namespace MessengerAPI.Services;

public class ChatService
{
    private AppDbContext _context;
    private IChatsFactory _chatsFactory;
    private UserService _userService;
    
    public ChatService(AppDbContext chatDataBase, IChatsFactory chatFactory, UserService userService)
    {
        _context = chatDataBase;
        _chatsFactory = chatFactory;
        _userService = userService;
    }
    // public User GetCompanion(int chatId, IUser currentUser)
    // {
    //     var d = GetChat(chatId);
    //
    //     foreach (var user in d.Participants)
    //     {
    //         if (currentUser.ID != user.ID)
    //         {
    //             return user;
    //         }
    //     }
    //
    //     return currentUser;
    // }

    public Chat CreatePrivateChat(List<User> participants)
    {
        var chat = _chatsFactory.CreateChat(participants);
        _context.Chats.Add(chat);
        _context.SaveChanges();
        return chat;
    }
    public bool RemoveChat(int chatId)
    {
        var chatToDelete = _context.Chats.Find(chatId);
        if (chatToDelete == null)
            return false;
        
        _context.Remove(chatToDelete);
        _context.SaveChanges();
        
        return true;
    }

    public void RemoveChats(List<int> chatIds)
    {
        var chatsToDelete = _context.Chats
            .Where(c => chatIds.Contains(c.Id))
            .ToList();
        
        foreach (var chat in chatsToDelete)
        {
            _context.Chats.Remove(chat);
        }

        _context.SaveChanges();
    }
    public Chat GetChat(int chatId) => _context.Chats.Find(chatId);
    public Chat GetChat(int user1Id, int user2Id)
    {
        return _context.Chats
            .Include(c => c.Users)
            .FirstOrDefault(c =>
                c.Users.Any(u => u.Id == user1Id) &&
                c.Users.Any(u => u.Id == user2Id) &&
                c.Users.Count == 2
            );
    }
    public List<Chat> GetChats(int user1Id)
    {
       return _context.Chats
            .Include(c => c.Users)
            .Where(c =>
                c.Users.Any(u => u.Id == user1Id)
            ).ToList();
    }

    public void ClearChatMessages(int user1Id, int user2Id)
    {
        var chatToEdit = GetChat(user1Id, user2Id);
        
        if (chatToEdit != null)
        {
            chatToEdit.Messages.Clear();
        }

        _context.SaveChanges();
    }
    public bool ClearChatMessages(int chatId)
    {
        var chatToEdit = GetChat(chatId);
        
        if (chatToEdit == null)
        {
            return false;
        }
        chatToEdit.Messages.Clear();
        _context.SaveChanges();
        return true;
    }

    public ICollection<User> GetParticipants(int chatId)
    {
        var chat = GetChat(chatId);

        if (chat != null)
        {
            return chat.Users;
        }

        return new List<User>();
    }
}