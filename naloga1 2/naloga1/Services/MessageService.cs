using System;
using naloga1.Factories;

namespace naloga1;

public interface IMessageService
{
    public void SendMessage(int chatId, IMessage message);
    public void SendMessage(int chatId, IUser sender, string text);
    public IMessage CreateTextMessage(IUser sender, string text);
    public IMessage CreateCodeMessage(IUser sender, string text, string language);
}

public class MessageService : IMessageService
{
    private readonly IChatService _chatService;
    private readonly IMessagesFactory _messagesFactory;

    public MessageService(IChatService chatService, IMessagesFactory messagesFactory)
    {
        _chatService = chatService;
        _messagesFactory = messagesFactory;
    } 
    
    public void SendMessage(int chatId, IMessage message)
    {
        var chat = _chatService.GetChat(chatId);
        chat.AddMessage(message);
    }

    public IMessage CreateTextMessage(IUser sender, string text) => _messagesFactory.CreateTextMessage(sender, text);

    public IMessage CreateCodeMessage(IUser sender, string text, string language) =>
        _messagesFactory.CreateCodeMessage(sender, text, language);

    public void SendMessage(int chatId, IUser sender, string text)
    {
        var chat = _chatService.GetChat(chatId);

        var message = _messagesFactory.CreateTextMessage(sender, text);
        chat.AddMessage(message);
    }
    
    public void SendCodeMessage(int chatId, IUser sender, string codeText, string language)
    {
        var chat = _chatService.GetChat(chatId);

        var message = _messagesFactory.CreateCodeMessage(sender, codeText, language);
        chat.AddMessage(message);
    }
}