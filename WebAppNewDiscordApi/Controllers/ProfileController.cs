using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAppNewDiscordApi.Data;
using WebAppNewDiscordApi.DataMappers;
using WebAppNewDiscordApi.DataTransferRequestObjects;
using WebAppNewDiscordApi.Entities;

namespace WebAppNewDiscordApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProfileController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProfileController(AppDbContext context)
        {
            _context = context;
        }

        // Get profile by userId
        [HttpGet("{userId}")]
        public async Task<IActionResult> GetProfile(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return NotFound($"User {userId} not found");

            return Ok(ProfileResponseMapper.MapToDto(user));
        }

        // Update profile (fio, login, phone, avatar)
        [HttpPut("Update")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto dto)
        {
            var user = await _context.Users.FindAsync(dto.UserId);
            if (user == null) return NotFound($"User {dto.UserId} not found");

            if (!string.IsNullOrEmpty(dto.Fio)) user.Fio = dto.Fio;
            if (!string.IsNullOrEmpty(dto.Login)) user.Login = dto.Login;
            if (!string.IsNullOrEmpty(dto.Phone)) user.Phone = dto.Phone;
            if (!string.IsNullOrEmpty(dto.AvatarUrl)) user.AvatarUrl = dto.AvatarUrl;

            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            return Ok(ProfileResponseMapper.MapToDto(user));
        }
    }
}
