using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace naloga1.ViewModels;

public class ChatCreationViewModel : INotifyPropertyChanged
{
    private IChatService _chatService;
    private IUserService _userService;
    private string _userName;
    private string _statusText;

    public string UserName
    {
        get => _userName;
        set
        {
            _userName = value;
            OnPropertyChanged();
        }
    }
    public string StatusText
    {
        get => _statusText;
        set
        {
            _statusText = value;
            OnPropertyChanged();
        }
    }
    public event PropertyChangedEventHandler? PropertyChanged;
    
    public Action? CloseAction { get; set; }
    
    protected void OnPropertyChanged([CallerMemberName] string name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public ICommand CreateChatCommand { get; }

    private bool CanCreate() =>
        !string.IsNullOrWhiteSpace(UserName);
    
    public ChatCreationViewModel(IChatService chatService, IUserService userService)
    {
        _chatService = chatService;
        _userService = userService;

        StatusText = "Please enter companion nickname";

        CreateChatCommand = new RelayCommand(CreateChat, CanCreate);
        
        PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(UserName))
            {
                ((RelayCommand)CreateChatCommand).RaiseCanExecuteChanged();
            }
        };
    }

    public void CreateChat()
    {
        StatusText = "Processing...";
        var companionUser = _userService.GetUser(UserName);
        if (companionUser != null && companionUser.Nickname != _userService.CurrentUser.Nickname)
        {
            _chatService.CreatePrivateChat([_userService.CurrentUser,companionUser]);
            StatusText = "Completed!";
            CloseAction?.Invoke();
        }
        else
        {
            StatusText = "No user with that name exist!";
        }
    }
}