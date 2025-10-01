using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using WebAppNewDiscordApi.DataMappers;
using WebAppNewDiscordApi.DataTransferRequestObjects;
using WebAppNewDiscordApi.Entities;
using WebAppNewDiscordApi.Services;

namespace WebAppNewDiscordApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;

        public AuthController(IUserService userService)
        {
            _userService = userService;
        }


        [HttpPost("GetUserByEmail")]
        public async Task<IActionResult> GetUserByEmail([FromBody] UserLoginEmailDto login)
        {
            try
            {
                if (string.IsNullOrEmpty(login.Email) || string.IsNullOrEmpty(login.Password))
                {
                    return BadRequest("User data is required");
                }

                User user = await _userService.GetUserAsync(login.Email, login.Password);
                if (user == null)
                {
                    return NotFound($"User {login.Email} Not Found");
                }

                return Ok(UserResponseMapper.MapToDto(user));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"🔥 Exception in GetUserByEmail: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }

        [HttpPost("GetUserByPhone")]
        public async Task<IActionResult> GetUserByPhone([FromBody] UserLoginPhoneDto login)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                User user = await _userService.GetUserAsync(login.Phone, login.Password);
                if (user == null)
                {
                    return NotFound($"User {login.Phone} Not Found");
                }

                // нужно убрать из ответа секретные поля + ненужные
                return Ok(UserResponseMapper.MapToDto(user));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"🔥 Exception in GetUserByPhone: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }

        [HttpPost("RegisterUser")]
        public async Task<IActionResult> RegisterUser([FromBody] RegisterUserDto newUser)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }


            //newUser.Password = Hash("sha256", newUser.Password);

            User user = await _userService.RegisterNewUserAsync(
                newUser.Fio, 
                newUser.Email, 
                newUser.Login, 
                newUser.Phone, 
                newUser.Password,
                newUser.IsEmailConfirmed
            );
            return Ok(UserResponseMapper.MapToDto(user));
        }

        [HttpPost("ForgotPassword")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto request)
        {
            if (string.IsNullOrEmpty(request.Email))
                return BadRequest("Email is required");

            bool result = await _userService.ResetPasswordAsync(request.Email);
            if (!result) return NotFound("User not found");

            return Ok("A new password has been sent to your email.");
        }

    }
}
