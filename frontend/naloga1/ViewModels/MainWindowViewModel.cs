using System;
using Avalonia.Threading;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using naloga1.UI;
using Tmds.DBus.Protocol;

namespace naloga1.ViewModels;

public class MainWindowViewModel : INotifyPropertyChanged
{
    public IUser CurrentUser;
    public IChat OpenedChat;
    public IUser CurrentCompanion;

    private IUserService _userService;
    private IChatService _chatService;
    private IMessageService _messageService;
    private IAvatarService _avatarService { get; set; }
    private IChatUiService _chatUiService { get; set; }
    public ObservableCollection<StackPanel> Messages { get; }
    public ObservableCollection<Border> Chats { get; }

    public Action ChatsChanged;
    public Action ChatDeleted;
    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
    
    private Image _userAvatar;
    public Image UserAvatar
    {
        get => _userAvatar;
        set
        {
            _userAvatar = value;
            OnPropertyChanged();
        }
    }

    private bool _leftPanelVisible = true;
    public bool LeftPanelVisible
    {
        get => _leftPanelVisible;
        set
        {
            _leftPanelVisible = value;
            OnPropertyChanged();
        }
    }

    private bool _newChatButtonVisible = false;
    public bool NewChatButtonVisible
    {
        get => _newChatButtonVisible;
        set
        {
            _newChatButtonVisible = value;
            OnPropertyChanged();
        }
    }

    private bool _chatPlaceHolderVisible = true;
    public bool ChatPlaceHolderVisible
    {
        get => _chatPlaceHolderVisible;
        set
        {
            _chatPlaceHolderVisible = value;
            OnPropertyChanged();
        }
    }
    
    private bool _chatGridVisible = false;
    public bool ChatGridVisible
    {
        get => _chatGridVisible;
        set
        {
            _chatGridVisible = value;
            OnPropertyChanged();
        }
    }

    private string _toggleButtonContent = "-";
    public string ToggleButtonContent
    {
        get => _toggleButtonContent;
        set
        {
            _toggleButtonContent = value;
            OnPropertyChanged();
        }
    }

    private string _messageInput;
    public string MessageInput
    {
        get => _messageInput;
        set
        {
            _messageInput = value;
            OnPropertyChanged();
        }
    }

    private string _accountNameTextButton = "Welcome!";
    public string AccountNameTextButton
    {
        get => _accountNameTextButton;
        set
        {
            _accountNameTextButton = value;
            OnPropertyChanged();
        }
    }
    
    public ICommand ToggleLeftPanelCommand { get; }
    public MainWindowViewModel(IUserService userService, IChatService chatService, 
        IMessageService messageService, IAvatarService avatarService, 
        IChatUiService chatUiService)
    {
        _userService = userService;
        _chatService = chatService;
        _messageService = messageService;
        _avatarService = avatarService;
        _chatUiService = chatUiService;

        Messages = new ObservableCollection<StackPanel>();
        Chats = new ObservableCollection<Border>();
        UserAvatar = new Image();
        ToggleLeftPanelCommand = new RelayCommand(TogglePanel);
        
        Subscribe();
    }
    private void Subscribe()
    {
        _userService.UserChanged += user => OnUserChanged(user);
        _chatService.ChatOpened += chat => OnChatOpened(chat.ID);
        _chatService.ChatRemoved += chat => OnChatRemoved(chat);
        _chatService.ChatCreated += () => OnChatCreated();
        _chatService.MessagesCleared += () => OnMessagesChanged();
    }
    
    private void OnUserChanged(IUser user)
    {
        Dispatcher.UIThread.Post(() =>
        {
            CurrentUser = user;
            _chatUiService.SetCurrentUser(user);
            _avatarService.LoadAvatar(UserAvatar, user.AvatarUrl);
            ChatsChanged?.Invoke();
            
            CloseChatUI();
            AccountNameTextButton = CurrentUser.Nickname;
            NewChatButtonVisible = true;
        });
    }
    
    private void OnChatCreated()
    {
        Dispatcher.UIThread.Post(() =>
        {
            if (CurrentUser != null)
            { 
                ChatsChanged?.Invoke();
            }
        });
    }
    private void OnMessagesChanged()
    {
        Dispatcher.UIThread.Post(() =>
        {
            UpdateMessages();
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

            if (OpenedChat?.ID == chat?.ID)
            {
                ChatDeleted?.Invoke();
            }
        });
    }
    public void CloseChat()
    {
        CloseChatUI();
        OpenedChat = null;
    }

    private void TogglePanel()
    {
        LeftPanelVisible = !LeftPanelVisible;
        ToggleButtonContent = (LeftPanelVisible ? "-" : "+");
    }
    public void OpenRegistration()
    {
        var registrationWindow = new RegistrationWindow(new RegistrationViewModel(_userService));
        registrationWindow.Show();
    }
    public void ShowChats()
    {
        Chats.Clear();
        
        foreach (var chatId in CurrentUser.ChatIDs)
        {
            var chatBorder = _chatUiService.CreateChatBorder(_chatService.GetCompanion(chatId, CurrentUser));
        
            chatBorder.Tag = chatId;
            Chats.Add(chatBorder);
        }
    }

    private Border _companionAvatar;

    public Border CompanionAvatar
    {
        get => _companionAvatar;
        set
        {
            _companionAvatar = value;
            OnPropertyChanged();
        }
    }
    private string _companionNickname;
    public string CompanionNickname
    {
        get => _companionNickname;
        set
        {
            _companionNickname = value;
            OnPropertyChanged();
        }
    }

    private void UpdateMessages()
    {
        Messages.Clear();

        foreach (var message in OpenedChat.Messages)
        {
            Messages.Add(_chatUiService.CreateMessageUI(message));
        }
    }

    private void CloseChatUI()
    {
        ChatPlaceHolderVisible = true;
        ChatGridVisible = false;
    }
    private void OpenChatUI()
    {
        ChatPlaceHolderVisible = false;
        ChatGridVisible = true;
    }
    public void OpenChat(int chatId)
    {
        OpenChatUI();
        
        var chat = _chatService.GetChat(chatId);
        OpenedChat = chat;
        CurrentCompanion = GetCompanion(chatId);
        
        UpdateMessages();

        CompanionAvatar  = _chatUiService.CreateAvatar(CurrentCompanion, 30, 30); // <- ЭТУ ЗАЛУПУ ТОЖЕ ПОМНЯТЬ НАДО
        CompanionNickname = CurrentCompanion.Nickname;
    }
    
    // Добавляем свойства для верхней панели
    private IUser GetCompanion(int chatId) => _chatService.GetCompanion(chatId, CurrentUser);
    public void SendMessage(string action, string language = null)
    {
        switch (action)
        {
            case "SendTextMessage":
                var textMessage = _messageService.CreateTextMessage(CurrentUser, MessageInput);
                _messageService.SendMessage(OpenedChat.ID, textMessage);
                Messages.Add(_chatUiService.CreateMessageUI(textMessage));
                MessageInput = string.Empty;
                break;
            case "SendCodeMessage":
                var codeMessage = _messageService.CreateCodeMessage(CurrentUser, MessageInput, language);
                _messageService.SendMessage(OpenedChat.ID, codeMessage);
                Messages.Add(_chatUiService.CreateMessageUI(codeMessage));
                MessageInput = string.Empty;
                break;
        }
    }
    public void GetMessageTest(string language = null)
    {
        _messageService.SendMessage(OpenedChat.ID, CurrentCompanion, MessageInput);
        Messages.Add(_chatUiService.CreateMessageUI(_messageService.CreateTextMessage(CurrentCompanion,MessageInput)));
        MessageInput = string.Empty;
    }
    public void OpenChatCreationWindow()
    {
        var chatCreationWindow = new ChatCreationWindow(new ChatCreationViewModel(_chatService, _userService));
        chatCreationWindow.Show();
    }

    public bool LoginTest(string nickName) =>
        _userService.Login(nickName);
    
    public void CreateTestUsers() // TEST FUNCTION - ДОБАВИТЬ В ДРУГОЙ ФАЙЛ
    {
        _userService.RegisterUser("Masturbek", "https://st4.depositphotos.com/3584053/21809/i/1600/depositphotos_218097352-stock-photo-african-peoples-beauty-concept-macho.jpg");
        
        _userService.RegisterUser("Igor", "https://cdn.weasyl.com/static/media/c8/c2/c7/c8c2c7ac23c2b0e546e75af3417d16f12f7af7cb2be79958f8791e27746ea788.png");
        
        _userService.RegisterUser("Malika", "https://cdn.weasyl.com/static/media/c8/c2/c7/c8c2c7ac23c2b0e546e75af3417d16f12f7af7cb2be79958f8791e27746ea788.png");
        
        _chatService.CreatePrivateChat([_userService.GetUser("Masturbek"), _userService.GetUser("Igor")]); // Timur <-> Igor
        _chatService.CreatePrivateChat([_userService.GetUser("Masturbek"), _userService.GetUser("Malika")]); // Timur <-> Malika
        _chatService.CreatePrivateChat([_userService.GetUser("Malika"), _userService.GetUser("Igor")]); // Malika <-> Igor
    }

    public void TestDeleteUser()
    {
        _userService.DeleteUser(_userService.GetUser("Igor").ID);
    }

    public void RegisterUser(string nickName, string AvatarURL)
    {
        _userService.RegisterUser(nickName, AvatarURL);
    }
    
    public void OpenEditChatWindow(int chatId)
    {
        var chatEditWindow = new ChatEditWindow(new ChatEditViewModel(_chatService, chatId));
        chatEditWindow.Show();
    }
}