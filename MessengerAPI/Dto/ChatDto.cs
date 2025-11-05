using MessengerAPI.Dto;

namespace naloga1.Dto;

public class ChatDto
{
    public required int Id { get; set; }
    public string Name { get; set; }
    public required List<UserDto> UsersDtos { get; set; }
    public required List<MessageResponseDto> Messages { get; set; }
}