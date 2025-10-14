using System.Linq;

namespace naloga1;

public interface IUserLifecycleService
{
    void DeleteUserWithChats(int userId);
}

public class UserLifecycleService : IUserLifecycleService
{
    private readonly IUserService _userService;
    private readonly IChatService _chatService;

    public UserLifecycleService(IUserService userService, IChatService chatService)
    {
        _userService = userService;
        _chatService = chatService;
    }

    public void DeleteUserWithChats(int userId) // <- ONLY FOR PRIVATE CHATS
    {
        var user = _userService.GetUser(userId);
        
        foreach (var chatId in user.ChatIDs.ToList())
        { 
            _chatService.RemoveChat(chatId);
        }
        
        _userService.DeleteUser(userId);
    }
}