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
    public class ChatController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ChatController(AppDbContext context)
        {
            _context = context;
        }

       
        [HttpPost("CreatePrivateChat")]
        public async Task<IActionResult> CreatePrivateChat([FromBody] CreateChatDto dto)
        {
            if (dto.User1Id == dto.User2Id)
                return BadRequest("Cannot create chat with yourself");

            var user1 = await _context.Users.FindAsync(dto.User1Id);
            var user2 = await _context.Users.FindAsync(dto.User2Id);

            if (user1 == null || user2 == null)
                return NotFound("One or both users not found");

            // Check if chat already exists
            var existingChat = await _context.Chats
                .Include(c => c.ChatUsers)
                .FirstOrDefaultAsync(c => !c.IsGroup &&
                    c.ChatUsers.Any(cu => cu.UserId == dto.User1Id) &&
                    c.ChatUsers.Any(cu => cu.UserId == dto.User2Id));

            if (existingChat != null)
                return Ok(existingChat.Id);

            // Create new chat
            var chat = new Chat { IsGroup = false, CreatedAt = DateTime.Now };
            _context.Chats.Add(chat);
            await _context.SaveChangesAsync();

            _context.ChatUsers.AddRange(
                new ChatUser { ChatId = chat.Id, UserId = dto.User1Id },
                new ChatUser { ChatId = chat.Id, UserId = dto.User2Id }
            );

            await _context.SaveChangesAsync();

            return Ok(chat.Id);
        }

        
        [HttpPost("SendMessage")]
        public async Task<IActionResult> SendMessage([FromBody] CreateMessageDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var chatExists = await _context.Chats.AnyAsync(c => c.Id == dto.ChatId);
            var userExists = await _context.Users.AnyAsync(u => u.Id == dto.SenderId);

            if (!chatExists) return NotFound($"Chat {dto.ChatId} not found");
            if (!userExists) return NotFound($"User {dto.SenderId} not found");

            var message = new Message
            {
                ChatId = dto.ChatId,
                SenderId = dto.SenderId,
                Content = dto.Content,
                Timestamp = DateTime.UtcNow
            };

            _context.Messages.Add(message);
            await _context.SaveChangesAsync();

            // Load sender for mapping
            await _context.Entry(message).Reference(m => m.Sender).LoadAsync();

            return Ok(MessageResponseMapper.MapToDto(message));
        }

        
        [HttpGet("GetMessages/{chatId}")]
        public async Task<IActionResult> GetMessages(int chatId)
        {
            var chat = await _context.Chats
                .Include(c => c.Messages)
                .ThenInclude(m => m.Sender)
                .FirstOrDefaultAsync(c => c.Id == chatId);

            if (chat == null) return NotFound($"Chat {chatId} not found");

            var messages = chat.Messages
                .OrderBy(m => m.Timestamp)
                .Select(MessageResponseMapper.MapToDto)
                .ToList();

            return Ok(messages);
        }
    }
}
