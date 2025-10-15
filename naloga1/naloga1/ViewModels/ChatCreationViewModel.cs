namespace naloga1.ViewModels;

public class ChatCreationViewModel
{
    private IChatService _chatService;
    private IUserService _userService;
    
    public ChatCreationViewModel(IChatService chatService, IUserService userService)
    {
        _chatService = chatService;
        _userService = userService;
    }

    public bool CreateChat(string nickName)
    {
        var companionUser = _userService.GetUser(nickName);
        if (companionUser != null)
        {
            _chatService.CreatePrivateChat([_userService.CurrentUser,companionUser]);
            return true;
        }
        return false;
    }
}