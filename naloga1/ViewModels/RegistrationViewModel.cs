using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace naloga1.ViewModels;

public class RegistrationViewModel : INotifyPropertyChanged
{
    private IUserService _userService;
    public event PropertyChangedEventHandler? PropertyChanged;
    private string _statusString;
    private string _nickName;
    private string _avatarURL;

    public string StatusString
    {
        get => _statusString;
        set
        {
            _statusString = value;
            OnPropertyChanged();
        }
    }
    public string NickName
    {
        get => _nickName;
        set
        {
            _nickName = value;
            OnPropertyChanged();
        }
    }
    public string AvatarUrl
    {
        get => _avatarURL;
        set
        {
            _avatarURL = value;
            OnPropertyChanged();
        }
    }

    public ICommand RegisterCommand { get; }
    public ICommand LoginCommand { get; }
    
    public Action? CloseAction { get; set; }
    
    private bool CanRegister() => 
        !string.IsNullOrWhiteSpace(NickName) && 
        !string.IsNullOrWhiteSpace(AvatarUrl);

    private bool CanLogin() =>
        !string.IsNullOrWhiteSpace(NickName);
    
    protected void OnPropertyChanged([CallerMemberName] string name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
    public RegistrationViewModel(IUserService userService)
    {
        _userService = userService;
        StatusString = "Please enter your name and AvatarURL.";
        
        RegisterCommand = new RelayCommand(RegisterUser, CanRegister);
        LoginCommand = new RelayCommand(Login, CanLogin);
        
        PropertyChanged += (_, e) =>
        {
            if (e.PropertyName is nameof(NickName) or nameof(AvatarUrl))
            {
                ((RelayCommand)RegisterCommand).RaiseCanExecuteChanged();
                ((RelayCommand)LoginCommand).RaiseCanExecuteChanged();
            }
        };
    }

    private void RegisterUser()
    {
        StatusString = "Processing...";
        if (_userService.RegisterUser(NickName, AvatarUrl))
        {
            StatusString = "Success! Login...";
            _userService.Login(NickName);
            CloseAction?.Invoke();
        } else
        {
            StatusString = "Error! Could not register user! (Name already taken!)";
        }
    }

    private void Login()
    {
        if (_userService.CurrentUser != _userService.GetUser(NickName) || _userService.CurrentUser == null)
        {
            if (_userService.Login(NickName))
            {
                CloseAction?.Invoke();
            }
            else
            {
                StatusString = "Unable to find user with this name!";
            }
        }
        else
        {
            StatusString = "Already on this account!";
        }
    }
}