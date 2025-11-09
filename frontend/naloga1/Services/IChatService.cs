using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using naloga1.Factories;

namespace naloga1;

public interface IChatService
{
    public void RemoveChat(int chatID);
    public void OpenChat(int chatId);
    public void CreatePrivateChat(List<IUser> participants);
    public IChat GetChat(int chatId);
    public IChat GetChat(IUser user1, IUser user2);
    public IUser GetCompanion(int chatId, IUser user);
    public void EditChat(IUser user1, IUser user2);
    public void EditChat(int chatId);
    public event Action ChatCreated;
    public event Action<IChat> ChatRemoved;
    public event Action<IChat> ChatOpened;
    public event Action MessagesCleared;
}
public class PrivateChatService : IChatService
{
    private IUserService _userService;
    private PrivateChatDataBase _chatDataBase;
    private IChatsFactory _chatsFactory;
    private int _nextChatId;
    public event Action ChatCreated;
    public event Action<IChat> ChatRemoved;
    public event Action<IChat> ChatOpened;
    public event Action MessagesCleared;
    
    public PrivateChatService(IUserService userService, PrivateChatDataBase chatDataBase, IChatsFactory chatFactory)
    {
        _chatDataBase = chatDataBase;
        _userService = userService;
        _chatsFactory = chatFactory;

        _userService.OnUserDeleted += collection => RemoveChats(collection.ToList());
        
        _nextChatId = 1;
    }
    public void CreatePrivateChat(IUser user)
    {
        var chat = _chatsFactory.CreateChat([_userService.CurrentUser, user]); 
        AddChatIDtoUser(chat.ID, [_userService.CurrentUser.ID, user.ID]);
        _chatDataBase.AddChat(chat.ID, chat);
        ChatCreated?.Invoke();
    }

    public IUser GetCompanion(int chatId, IUser currentUser)
    {
        var d = GetChat(chatId);

        foreach (var user in d.Participants)
        {
            if (currentUser.ID != user.ID)
            {
                return user;
            }
        }

        return currentUser;
    }

    public void CreatePrivateChat(List<IUser> participants)
    {
        var chat = _chatsFactory.CreateChat(participants);
        _userService.AddChatIDtoUser(chat.ID, [participants[0].ID, participants[1].ID]);
        _chatDataBase.AddChat(chat.ID, chat);
        ChatCreated?.Invoke();
    }
    public void RemoveChat(int chatID)
    {
        if (_chatDataBase.Contains(chatID))
        {
            var chatToDelete = _chatDataBase.GetChat(chatID).Participants;
            _userService.RemoveChatFromUser(chatID, chatToDelete);
            _chatDataBase.RemoveChat(chatID);
            ChatRemoved?.Invoke(GetChat(chatID));
        }
    }

    public void RemoveChats(List<int> chatIds)
    {
        foreach (var chatId in chatIds)
        {
            RemoveChat(chatId);
        }
    }
    public IChat GetChat(int chatID) => _chatDataBase.GetChat(chatID);
    public IChat GetChat(IUser user1, IUser user2)
    { 
        return _chatDataBase.GetChat(user1, user2);
    }

    public void OpenChat(int chatId)
    {
        var chat = GetChat(chatId);
        ChatOpened?.Invoke(chat);
    }
    public void AddChatIDtoUser(int chatID, List<int> usersIds)
    {
        _userService.AddChatIDtoUser(chatID, usersIds);
    }

    public void EditChat(IUser user1, IUser user2)
    {
        var chatToEdit = GetChat(user1, user2);
        if (chatToEdit != null)
        {
            chatToEdit.ClearMessages();
            MessagesCleared?.Invoke();
        }
    }
    public void EditChat(int chatId)
    {
        var chatToEdit = GetChat(chatId);
        if (chatToEdit != null)
        {
            chatToEdit.ClearMessages();
            MessagesCleared?.Invoke();
        }
    }
}
