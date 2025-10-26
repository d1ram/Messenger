namespace naloga1;

public class ContactItem
{
    public IUser User { get; set; }
    public int ChatId { get; set; }
    public string Nickname => User.Nickname;
    public string Status => User.Online ? "Online" : "Offline";
    public string AvatarUrl => User.AvatarUrl;
    public string LastSeen => User.LastSeen.ToString("HH:mm:ss zz");
}