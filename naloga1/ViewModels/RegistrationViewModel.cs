namespace naloga1.ViewModels;

public class RegistrationViewModel
{
    private IUserService _userService;

    public RegistrationViewModel(IUserService userService)
    {
        _userService = userService;
    }

    public bool RegisterUser(string nickName, string avatarUrl)
    {
        if (_userService.RegisterUser(nickName, avatarUrl))
        {
            _userService.Login(nickName);
            return true;
        }
        
        return false;
    }

    public bool Login(string nickName)
    {
        if (_userService.CurrentUser != _userService.GetUser(nickName))
        {
            return _userService.Login(nickName);
        }

        return false;
    }
}