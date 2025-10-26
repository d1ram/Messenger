using System;
using System.Collections.Generic;

namespace naloga1.Factories;

public interface IChatsFactory
{
    IChat CreateChat(List<IUser> participant);
}

public class ChatsFactory : IChatsFactory
{
    private readonly IChatFactory _privateChatFactory;
    private readonly Random _randomIdGenerator;

    public ChatsFactory(IChatFactory privateChatFactory)
    {
        _privateChatFactory = privateChatFactory;
        _randomIdGenerator = new Random();
    }

    private int GenerateId() => _randomIdGenerator.Next();

    public IChat CreateChat(List<IUser> participant) => _privateChatFactory.CreateChat(participant, GenerateId());
}