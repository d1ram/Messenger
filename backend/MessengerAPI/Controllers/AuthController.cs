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
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public IActionResult LoginToAccount([FromBody] LoginDto dto)
        {
            var user = _authService.Login(dto.Nickname);
            if (user == null)
                return Unauthorized();
            
            return Ok(DtoConverter.userToDto(user));
        }
        
        [HttpPost("register")]
        public IActionResult RegisterNewAccount([FromBody] UserDto dto)
        {
            var user = _authService.RegisterUser(dto.Nickname, dto.AvatarUrl);
            if (user == null)
                return BadRequest("Nickname is already taken");
            
            var userDto = DtoConverter.userToDto(user);
            
            return Ok(userDto);
        }
    }
}