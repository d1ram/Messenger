using System;
using System.Collections.Generic;

namespace naloga1.Factories;

public interface IChatFactory
{
    IChat CreateChat(List<IUser> participants, int chatId);
}

public class PrivateChatFactory : IChatFactory
{
    public IChat CreateChat(List<IUser> participants, int chatId) => new PrivateChat(participants[0], participants[1], chatId);
}