using MessengerAPI.Models;

namespace MessengerAPI.Services;

public class AuthService
{
    private readonly UserService _userService;

    public AuthService(UserService userService)
    {
        _userService = userService;
    }

    public User RegisterUser(string nickname, string avatarUrl)
    {
        if (_userService.GetUserByNickname(nickname) != null)
            return null;

        var user = _userService.CreateUser(nickname, avatarUrl);
        _userService.SaveChanges();
        return user;
    }
    
    public User Login(string nickname)
    {
        var user = _userService.GetUserByNickname(nickname);
        return user;
    }
}