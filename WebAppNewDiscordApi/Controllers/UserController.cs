using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAppNewDiscordApi.Data;
using WebAppNewDiscordApi.DataTransferRequestObjects;
using WebAppNewDiscordApi.Entities;

namespace WebAppNewDiscordApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UserController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UserController(AppDbContext context)
        {
            _context = context;
        }

        // Update display name and status
        [HttpPut("UpdateBasic")]
        public async Task<IActionResult> UpdateBasic([FromBody] UpdateProfileBasicDto dto)
        {
            var user = await _context.Users.FindAsync(dto.UserId);
            if (user == null) return NotFound($"User {dto.UserId} not found");

            user.Fio = string.IsNullOrEmpty(dto.DisplayName) ? user.Fio : dto.DisplayName;
            user.Status = string.IsNullOrEmpty(dto.Status) ? user.Status : dto.Status;

            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            return Ok("Profile updated successfully");
        }

        // Update avatar separately
        [HttpPut("UpdateAvatar")]
        public async Task<IActionResult> UpdateAvatar([FromBody] UpdateAvatarDto dto)
        {
            var user = await _context.Users.FindAsync(dto.UserId);
            if (user == null) return NotFound($"User {dto.UserId} not found");

            user.AvatarUrl = dto.AvatarUrl;

            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            return Ok("Avatar updated successfully");
        }

        
        [HttpGet("All")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _context.Users
                .Select(u => new {
                    u.Id,
                    u.Fio,
                    u.Login,
                    u.Email,
                    u.AvatarUrl
                })
                .ToListAsync();

            return Ok(users);
        }

    }
}
