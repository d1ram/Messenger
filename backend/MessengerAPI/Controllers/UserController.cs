using MessengerAPI.Models;
using MessengerAPI.Data;
using MessengerAPI.Dto;
using MessengerAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace MessengerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly UserService _userService;
        private readonly ChatService _chatService;

        public UserController(UserService userService, ChatService chatService)
        {
            _userService = userService;
            _chatService = chatService;
        }

        [HttpGet("by-id/{id}", Name = "GetUserById")]
        public IActionResult GetUserById(int id)
        {
            var user = _userService.GetUserById(id);
            if (user == null) return NotFound();
            var response = new UserDto
            {
                Id = user.Id,
                Nickname = user.NickName,
                AvatarUrl = user.AvatarUrl
            };
            return Ok(response);
        }
        [HttpGet("by-nickname/{nickname}", Name = "GetUserByNickname")]
        public IActionResult GetUserByNickname(string nickname)
        {
            var user = _userService.GetUserByNickname(nickname);
            if (user == null) 
                return NotFound();
            
            var response = new UserDto
            {
                Id = user.Id,
                Nickname = user.NickName,
                AvatarUrl = user.AvatarUrl
            };
            return Ok(response);
        }
        [HttpGet("companion")]
        public IActionResult GetCompanion(int chatId, UserDto dto)
        {
            var chat = _chatService.GetChat(chatId);
            var user = _userService.GetCompanion(chat.Users, dto.Id);

            if (chat == null || user == null)
                return NotFound();

            var response = new UserDto
            {
                Id = user.Id,
                Nickname = user.NickName,
                AvatarUrl = user.AvatarUrl
            };
            
            return Ok(response);
        }

        [HttpDelete]
        public IActionResult DeleteUser(int userId)
        {
            return (_userService.DeleteUser(userId) ? Ok() : NotFound());
        }
    }
}