namespace MessengerAPI.Models;

public abstract class User
{
    public int Id { get; set; }
    public string NickName { get; set; }
    public string AvatarUrl { get; set; }
    
    public ICollection<Chat> Chats { get; set; }
}

public class StandartUser : User {}