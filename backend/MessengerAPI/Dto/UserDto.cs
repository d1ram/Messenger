using MessengerAPI.Models;

namespace MessengerAPI.Dto;

public class UserDto
{
    public int Id { get; set; }
    public required string Nickname { get; set; }
    public required string AvatarUrl { get; set; }
}

public class LoginDto
{
    public required string Nickname { get; set; }
}