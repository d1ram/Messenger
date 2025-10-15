using System;
using System.Collections.ObjectModel;
using Avalonia.Threading;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;
using naloga1.UI;

namespace naloga1.ViewModels;

public class MainWindowViewModel
{
    public IUser CurrentUser;
    public IChat OpenedChat;
    public IUser CurrentCompanion;

    private IUserService _userService;
    private IChatService _chatService;
    private IMessageService _messageService;
    public IAvatarService _avatarService { get; set; }
    public IChatUiService _chatUiService { get; set; }

    public Action ChatsChanged;
    
    public bool IsNewChatButtonVisible = false;
    
    private Image _userAvatar;
    public Image UserAvatar
    {
        get => _userAvatar;
        set => _userAvatar = value;
    }

    public MainWindowViewModel(IUserService userService, IChatService chatService, 
        IMessageService messageService, IAvatarService avatarService, 
        IChatUiService chatUiService)
    {
        _userService = userService;
        _chatService = chatService;
        _messageService = messageService;
        _avatarService = avatarService;
        _chatUiService = chatUiService;

        _userAvatar = new Image();
        
        Subscribe();

        CreateTestUsers();
    }
    public MainWindowViewModel(IUserService userService, IChatService chatService, 
        IMessageService messageService)
    {
        _userService = userService;
        _chatService = chatService;
        _messageService = messageService;
        
        Subscribe();

        CreateTestUsers();
    }
    private void Subscribe()
    {
        _userService.UserChanged += user => OnUserChanged(user);
        _chatService.ChatOpened += chat => OnChatOpened(chat.ID);
        _chatService.ChatRemoved += chat => OnChatRemoved(chat);
    }
    
    private void OnUserChanged(IUser user)
    {
        Dispatcher.UIThread.Post(() =>
        {
            CurrentUser = user;
            _chatUiService.SetCurrentUser(user);
            _avatarService.LoadAvatar(UserAvatar, user.AvatarUrl);
            IsNewChatButtonVisible = true;
            ChatsChanged?.Invoke();
        });
    }
    
    private void OnChatCreated() // <- нужно будет поменять
    {
        Dispatcher.UIThread.Post(() =>
        {
            ChatsChanged?.Invoke();
        });
    }
    private void OnChatOpened(int chat)
    {
        Dispatcher.UIThread.Post(() =>
        {
            OpenChat(chat);
        });
    }
    private void OnChatRemoved(IChat chat)
    {
        Dispatcher.UIThread.Post(() =>
        {
            ShowChats();

            if (OpenedChat?.ID == chat.ID)
            {
                CloseChat();
            }
        });
    }
    public void CloseChat()
    {
        OpenedChat = null;
    }
    
    public void OpenRegistration()
    {
        // var registrationWindow = new RegistrationWindow();
        // registrationWindow.Show();
    }
    public List<Border> ShowChats()
    {
        List<Border> listOfBordersTemp = new List<Border>();
        foreach (var chatId in CurrentUser.ChatIDs)
        {
            var chat = _chatService.GetChat(chatId);
            var chatBorder = _chatUiService.CreateChatBorder(_chatService.GetCompanion(chatId, CurrentUser).Nickname);
        
            // Передаем chatId в Tag, чтобы можно было получить в обработчике
            chatBorder.Tag = chatId;
            listOfBordersTemp.Add(chatBorder);
        }
        return listOfBordersTemp;
    }
    
    public Border CompanionAvatar { get; private set; }
    public string CompanionNickname { get; private set; }
    public List<StackPanel> OpenChat(int chatId)
    {
        var chat = _chatService.GetChat(chatId);
        OpenedChat = chat;
        CurrentCompanion = GetCompanion(chatId);
        List<StackPanel> listOfMessages = new List<StackPanel>();

        foreach (var message in chat.Messages)
        {
            listOfMessages.Add(_chatUiService.CreateMessageUI(message));
        }

        // Обновляем данные для верхней панели
        CompanionAvatar  = _chatUiService.CreateAvatar(CurrentCompanion, 30, 30);
        CompanionNickname = CurrentCompanion.Nickname;

        return listOfMessages;
    }
    
    // Добавляем свойства для верхней панели
    public string GetCompanionNickName(int chatId) => GetCompanion(chatId).Nickname;
    private IUser GetCompanion(int chatId) => _chatService.GetCompanion(chatId, CurrentUser);
    
    public StackPanel SendMessage(string action, string messageText, string language = null)
    {
        switch (action)
        {
            case "SendTextMessage": // <- registration through service
                var textMessage = _messageService.CreateTextMessage(CurrentUser, messageText);
                _messageService.SendMessage(OpenedChat.ID, textMessage);
                return _chatUiService.CreateMessageUI(textMessage);
            case "SendCodeMessage":
                var codeMessage = _messageService.CreateCodeMessage(CurrentUser, messageText, language);
                _messageService.SendMessage(OpenedChat.ID, codeMessage);
                return _chatUiService.CreateMessageUI(codeMessage);
            default:
                return null;
        }
    }
    public StackPanel GetMessageTest(string text, string language = null)
    {
        _messageService.SendMessage(OpenedChat.ID, CurrentCompanion, text);
        return _chatUiService.CreateMessageUI(_messageService.CreateTextMessage(CurrentCompanion,text));
    }
    public void OpenChatCreationWindow()
    {
        // var settingsWindow = new ChatCreationWindow();
        // settingsWindow.Show();
    }

    public bool Login(string nickName) =>
        _userService.Login(nickName);
    
    public void CreateTestUsers() // TEST FUNCTION - ДОБАВИТЬ В ДРУГОЙ ФАЙЛ
    {
        _userService.CreateUser("Masturbek", "https://st4.depositphotos.com/3584053/21809/i/1600/depositphotos_218097352-stock-photo-african-peoples-beauty-concept-macho.jpg");
        
        _userService.CreateUser("Igor", "https://cdn.weasyl.com/static/media/c8/c2/c7/c8c2c7ac23c2b0e546e75af3417d16f12f7af7cb2be79958f8791e27746ea788.png");
        
        _userService.CreateUser("Malika", "https://cdn.weasyl.com/static/media/c8/c2/c7/c8c2c7ac23c2b0e546e75af3417d16f12f7af7cb2be79958f8791e27746ea788.png");
        
        _chatService.CreatePrivateChat([_userService.GetUser("Masturbek"), _userService.GetUser("Igor")]); // Timur <-> Igor
        _chatService.CreatePrivateChat([_userService.GetUser("Masturbek"), _userService.GetUser("Malika")]); // Timur <-> Malika
        _chatService.CreatePrivateChat([_userService.GetUser("Malika"), _userService.GetUser("Igor")]); // Malika <-> Igor
    }
}