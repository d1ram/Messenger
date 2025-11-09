using System;

namespace naloga1.Factories;

public interface IMessagesFactory
{
    IMessage CreateTextMessage(IUser sender, string text);
    IMessage CreateCodeMessage(IUser sender, string codeText, string language);
}

public class MessagesFactory : IMessagesFactory
{
    private readonly ITextMessageFactory _textFactory;
    private readonly ICodeMessageFactory _codeFactory;
    private readonly Random _randomIdGenerator;

    public MessagesFactory(ITextMessageFactory textMessageFactory, ICodeMessageFactory codeMessageFactory)
    {
        _textFactory = textMessageFactory;
        _codeFactory = codeMessageFactory;
        _randomIdGenerator = new Random();
    }

    private int GenerateId() => _randomIdGenerator.Next();

    public IMessage CreateTextMessage(IUser sender, string text) => 
        _textFactory.CreateMessage(sender, text, GenerateId());

    public IMessage CreateCodeMessage(IUser sender, string codeText, string language) =>
        _codeFactory.CreateMessage(sender, codeText, GenerateId(), language);
}