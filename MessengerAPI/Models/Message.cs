using MessengerAPI.Models;
public abstract class Message
{
    public int Id { get; set; }
    public int ChatId { get; set; }
    public Chat Chat { get; set; }
    public int UserId { get; set; }
    public User User { get; set; }
    public DateTime SentAt { get; set; }
}

public class TextMessage : Message
{
    public string Text { get; set; }
}

public class CodeMessage : Message
{
    public string Code { get; set; }
    public string Language { get; set; }
}