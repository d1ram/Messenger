using MessengerAPI.Dto;
using MessengerAPI.Models;
using naloga1.Dto;

namespace MessengerAPI.Converter;

public class DtoConverter
{
    public static MessageResponseDto messageToDto(Message message)
    {
        if (message == null)
            return null;
        switch (message)
        {
            case TextMessage tm:
                return new MessageResponseDto
                {
                    Id = tm.Id,
                    ChatId = tm.ChatId,
                    UserId = tm.UserId,
                    SentAt = tm.SentAt,
                    Text = tm.Text
                };
            case CodeMessage cm:
                return new MessageResponseDto
                {
                    Id = cm.Id,
                    ChatId = cm.ChatId,
                    UserId = cm.UserId,
                    SentAt = cm.SentAt,
                    Code = cm.Code,
                    Language = cm.Language
                };
            default:
                return null;
        }
    }
    public static UserDto userToDto(User user)
    {
        if (user == null)
            return null;
        return new UserDto
        {
            Id = user.Id,
            AvatarUrl = user.AvatarUrl,
            Nickname = user.NickName
        };
    }
    public static ChatDto chatToDto(Chat chat)
    {
        if (chat == null)
            return null;

        var messagesDtos = new List<MessageResponseDto>();
        if (chat.Messages != null)
        {
            foreach (var message in chat.Messages)
            {
                if (message != null)
                    messagesDtos.Add(DtoConverter.messageToDto(message));
            }
        }

        var usersDtos = new List<UserDto>();
        if (chat.Users != null)
        {
            foreach (var user in chat.Users)
            {
                if (user != null)
                    usersDtos.Add(DtoConverter.userToDto(user));
            }
        }

        return new ChatDto
        {
            Id = chat.Id,
            Name = chat.Name,
            Messages = messagesDtos,
            UsersDtos = usersDtos
        };
    }


    public static Message dtoToMessage(MessageResponseDto dto)
    {
        if (dto == null)
            return null;

        if (!string.IsNullOrWhiteSpace(dto.Code))
        {
            return new CodeMessage
            {
                Id = dto.Id,
                ChatId = dto.ChatId,
                UserId = dto.UserId,
                SentAt = dto.SentAt,
                Code = dto.Code,
                Language = dto.Language
            };
        }

        return new TextMessage
        {
            Id = dto.Id,
            ChatId = dto.ChatId,
            UserId = dto.UserId,
            SentAt = dto.SentAt,
            Text = dto.Text
        };
    }
    
    public static User dtoToUser(UserDto dto)
    {
        if (dto == null)
            return null;

        return new StandartUser()
        {
            Id = dto.Id,
            AvatarUrl = dto.AvatarUrl,
            NickName = dto.Nickname
        };
    }

    public static Chat dtoToChat(ChatDto chatDto)
    {
        if (chatDto == null)
            return null;

        var chat = new PrivateChat
        {
            Id = chatDto.Id,
            Name = chatDto.Name,
            Messages = new List<Message>(),
            Users = new List<User>()
        };

        foreach (var msgDto in chatDto.Messages)
            chat.Messages.Add(dtoToMessage(msgDto));

        foreach (var usrDto in chatDto.UsersDtos)
            chat.Users.Add(dtoToUser(usrDto));

        return chat;
    }

}