using MessengerAPI.Converter;
using MessengerAPI.Models;
using MessengerAPI.Data;
using MessengerAPI.Dto;
using MessengerAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace MessengerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MessageController : ControllerBase
    {
        private readonly MessageService _messageService;

        public MessageController(ChatService chatService, UserService userService, MessageService messageService)
        {
            _messageService = messageService;
        }

        [HttpGet("id")]
        public IActionResult GetMessage(int messageId)
        {
            var message = _messageService.GetMessage(messageId);
            if (message == null)
                return NotFound();
            return Ok(message);
        }
        
        [HttpGet("chatmessages")]
        public IActionResult GetChatMessages(int chatId)
        {
            var messages = _messageService.GetChatMessages(chatId);
            var messagesDtos = new List<MessageResponseDto>();
            foreach (var message in messages)
            {
                messagesDtos.Add(DtoConverter.messageToDto(message));
            }
            return Ok(messagesDtos);
        }
    }
}