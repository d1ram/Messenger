using MessengerAPI.Data;
using MessengerAPI.Factories;
using MessengerAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace MessengerAPI.Services;

public class MessageService
{
    private readonly IMessagesFactory _messagesFactory;
    private readonly AppDbContext _context;
    
    public MessageService(IMessagesFactory messagesFactory, AppDbContext messagesDb)
    {
        _messagesFactory = messagesFactory;
        _context = messagesDb;
    }

    public List<Message> GetChatMessages(int chatId)
    {
        return _context.Messages
            .Include(m => m.User)  // подгружаем отправителя
            .Include(m => m.Chat)  // подгружаем чат
            .Where(m => m.ChatId == chatId)
            .OrderBy(m => m.SentAt) // сортировка по времени отправки
            .ToList();
    }
    
    public TextMessage CreateTextMessage(User sender, Chat chat, string text) => 
        _messagesFactory.CreateTextMessage(sender, chat, text);

    public CodeMessage CreateCodeMessage(User sender, Chat chat, string code, string language) =>
        _messagesFactory.CreateCodeMessage(sender, chat, code, language);

    public TextMessage SendTextMessage(User sender, Chat chat, string text)
    {
        if (!chat.Users.Contains(sender)) 
            throw new InvalidOperationException("User not in chat");
        
        var message = CreateTextMessage(sender, chat, text);
        _context.Messages.Add(message);
        _context.SaveChanges();
        return message;
    }
        
    public CodeMessage SendCodeMessage(User sender, Chat chat, string code, string language)
    {
        if (!chat.Users.Contains(sender)) 
            throw new InvalidOperationException("User not in chat");
        
        var message = CreateCodeMessage(sender, chat, code, language);
        _context.Messages.Add(message);
        _context.SaveChanges();
        return message;
    }

    public Message GetMessage(int messageId) =>
        _context.Messages.Find(messageId);
}