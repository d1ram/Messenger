using MessengerAPI.Converter;
using MessengerAPI.Models;
using MessengerAPI.Data;
using MessengerAPI.Dto;
using MessengerAPI.Services;
using Microsoft.AspNetCore.Mvc;
using naloga1.Dto;

namespace MessengerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatController : ControllerBase
    {
        private readonly ChatService _chatService;
        private readonly UserService _userService;

        public ChatController(ChatService chatService, UserService userService)
        {
            _chatService = chatService;
            _userService = userService;
        }

        [HttpGet("by-id/{chatId}")]
        public IActionResult GetChat(int chatId)
        {
            var chat = _chatService.GetChat(chatId);
            if (chat == null) 
                return NotFound();
            
            return Ok(DtoConverter.chatToDto(chat));
        }
        [HttpGet("chats/{userId}")]
        public IActionResult GetChats(int userId)
        {
            var chats = _chatService.GetChats(userId);
            var chatsDtos = new List<ChatDto>();
            foreach (var chat in chats)
            {
                chatsDtos.Add(DtoConverter.chatToDto(chat));
            }
            return Ok(chatsDtos);
        }

        [HttpPost("create")]
        public IActionResult CreateChat([FromBody] List<int> usersIds)
        {
            var users = _userService.GetUsersById(usersIds);
            var chat = _chatService.CreatePrivateChat(users);

            var chatDto = DtoConverter.chatToDto(chat);
            return CreatedAtAction(nameof(GetChat), new { id = chatDto.Id }, chatDto);
        }

        [HttpPost("delete/{chatId}")]
        public IActionResult DeleteChat([FromBody] int chatId)
        {
            var response = _chatService.RemoveChat(chatId);

            return (response ? Ok() : NotFound());
        }

        [HttpPost("clear/{chatId}")]
        public IActionResult ClearChat([FromBody] int chatId)
        {
            var response = _chatService.ClearChatMessages(chatId);

            return (response ? Ok() : NotFound());
        }
    }
}