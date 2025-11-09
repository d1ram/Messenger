using MessengerAPI.Models;

namespace MessengerAPI.Factories;

public interface IMessagesFactory
{
    TextMessage CreateTextMessage(User user, Chat chat, string text);
    CodeMessage CreateCodeMessage(User user, Chat chat, string code, string language);
}

public class MessagesFactory : IMessagesFactory
{
    private readonly TextMessageFactory _textFactory;
    private readonly CodeMessageFactory _codeFactory;
    private readonly Random _randomIdGenerator;

    public MessagesFactory(TextMessageFactory textMessageFactory, CodeMessageFactory codeMessageFactory)
    {
        _textFactory = textMessageFactory;
        _codeFactory = codeMessageFactory;
        _randomIdGenerator = new Random();
    }


    public TextMessage CreateTextMessage(User user, Chat chat, string text) => 
        _textFactory.CreateMessage(user, chat, text);

    public CodeMessage CreateCodeMessage(User user, Chat chat, string code, string language) =>
        _codeFactory.CreateMessage(user, chat, code, language);
}