using System;
using System.Collections.Generic;
using naloga1.Factories;

namespace naloga1;

public interface IChatService
{
    public void RemoveChat(int chatID);
    public void OpenChat(int chatId);
    public void CreatePrivateChat(List<IUser> participants);
    public IChat GetChat(int chatId);
}
public class PrivateChatService : IChatService
{
    private IUserService _userService;
    private IChatDataBase _chatDataBase;
    private IChatsFactory _chatsFactory;
    private int _nextChatId;
    public event Action ChatCreated;
    public event Action ChatRemoved;
    public event Action<IChat> ChatOpened;
    

    public PrivateChatService(IUserService userService, IChatDataBase chatDataBase, IChatsFactory chatFactory)
    {
        _chatDataBase = chatDataBase;
        _userService = userService;
        _chatsFactory = chatFactory;
        _nextChatId = 1;
    }
    public void CreatePrivateChat(IUser user)
    {
        var chat = _chatsFactory.CreateChat([_userService.CurrentUser, user]); 
        AddChatIDtoUser(chat.ID, [_userService.CurrentUser.ID, user.ID]);
        _chatDataBase.AddChat(chat.ID, chat);
        ChatCreated?.Invoke();
    }
    public void CreatePrivateChat(List<IUser> participants)
    {
        var chat = _chatsFactory.CreateChat(participants);
        _chatDataBase.AddChat(chat.ID, chat);
        ChatCreated?.Invoke();
    }
    public void RemoveChat(int chatID)
    {
        if (_chatDataBase.Contains(chatID))
        {
            _chatDataBase.RemoveChat(chatID);
            ChatRemoved?.Invoke();
        }
    }
    public IChat GetChat(int chatID) => _chatDataBase.GetChat(chatID);
    
    public void OpenChat(int chatId)
    {
        var chat = GetChat(chatId);
        ChatOpened?.Invoke(chat);
    }
    public void AddChatIDtoUser(int chatID, List<int> usersIds)
    {
        _userService.AddChatIDtoUser(chatID, usersIds);
    }
}
