namespace MessengerAPI.Dto;
public class MessageResponseDto
{
    public required int Id { get; set; }
    public required int ChatId { get; set; }
    public required int UserId { get; set; }
    public string Text { get; set; }       // для TextMessage
    public string Code { get; set; }       // для CodeMessage
    public string Language { get; set; }   // для CodeMessage
    public required DateTime SentAt { get; set; }
}