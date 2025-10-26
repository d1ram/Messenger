using System;

namespace naloga1.Factories;

public interface IMessageFactory {}

public interface ITextMessageFactory : IMessageFactory
{
    public IMessage CreateMessage(IUser sender, string text, int messageId);
}

public class TextMessageFactory : ITextMessageFactory
{
    public IMessage CreateMessage(IUser sender, string text, int messageId) =>
        new TextMessage(sender, text, messageId, DateTime.Now);
}

public interface ICodeMessageFactory : IMessageFactory
{
    public IMessage CreateMessage(IUser sender, string codeText, int messageId, string language);
}

public class CodeMessageFactory : ICodeMessageFactory
{
    public IMessage CreateMessage(IUser sender, string codeText, int messageId, string language) =>
        new CodeMessage(sender, codeText, messageId, language, DateTime.Now);
}
