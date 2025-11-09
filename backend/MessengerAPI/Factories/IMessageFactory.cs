using MessengerAPI.Models;

namespace MessengerAPI.Factories;

public class TextMessageFactory
{
    public TextMessage CreateMessage(User user, Chat chat, string text)
    {
        var newTextMessage = new TextMessage();
        newTextMessage.Chat = chat;
        newTextMessage.ChatId = chat.Id;
        newTextMessage.User = user;
        newTextMessage.UserId = user.Id;
        newTextMessage.Text = text;
        newTextMessage.SentAt = DateTime.Now;
        return newTextMessage;
    }
}

public class CodeMessageFactory
{
    public CodeMessage CreateMessage(User user, Chat chat, string code, string language)
    {
        var newCodeMessage = new CodeMessage();
        newCodeMessage.Chat = chat;
        newCodeMessage.ChatId = chat.Id;
        newCodeMessage.User = user;
        newCodeMessage.UserId = user.Id;
        newCodeMessage.Code = code;
        newCodeMessage.SentAt = DateTime.Now;
        newCodeMessage.Language = language;
        return newCodeMessage;
    }
}
